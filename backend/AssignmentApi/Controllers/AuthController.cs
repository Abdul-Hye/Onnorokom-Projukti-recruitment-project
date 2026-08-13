using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Models;
using AssignmentApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AssignmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext dbContext, ITokenService tokenService, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            var passwordIsValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!passwordIsValid)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            // Check if teacher account is disabled
            if (user.Role == Role.Teacher && !user.IsActive)
            {
                return Unauthorized(new { message = "Your teacher account has been disabled. Please contact the administrator." });
            }

            var token = _tokenService.CreateToken(user);
            return Ok(new LoginResponse
            {
                Token = token,
                Role = user.Role.ToString(),
                Email = user.Email,
                FullName = user.FullName,
                NumericId = user.NumericId
            });
        }

        [HttpPost("register")]
        [Authorize(Policy = "RequireAdmin")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (await _dbContext.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "Email is already taken." });
            }

            // Generate numeric ID based on role
            int baseNumber = request.Role switch
            {
                Role.Admin => 10000,
                Role.Teacher => 20000,
                Role.Student => 30000,
                _ => 0
            };

            var maxNumericId = await _dbContext.Users
                .Where(u => u.Role == request.Role)
                .MaxAsync(u => (int?)u.NumericId) ?? baseNumber;

            var user = new User
            {
                Id = Guid.NewGuid(),
                NumericId = maxNumericId + 1,
                Email = request.Email,
                FullName = request.FullName,
                Role = request.Role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(null, new { user.Id, user.NumericId, user.Email, user.FullName, user.Role });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null)
            {
                // Don't reveal that the user doesn't exist
                return Ok(new { message = "If an account with this email exists, a password reset link has been sent." });
            }

            // Only allow Admin password reset for now
            if (user.Role != Role.Admin)
            {
                return Ok(new { message = "If an account with this email exists, a password reset link has been sent." });
            }

            // Generate a secure random token
            var tokenBytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(tokenBytes);
            var token = Convert.ToBase64String(tokenBytes).Replace("/", "_").Replace("+", "-").Replace("=", "");

            // Set expiration to 1 hour from now
            var expiresAt = DateTime.UtcNow.AddHours(1);

            // Create password reset token
            var resetToken = new PasswordResetToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = token,
                ExpiresAt = expiresAt,
                CreatedAt = DateTime.UtcNow,
                IsUsed = false
            };

            _dbContext.PasswordResetTokens.Add(resetToken);
            await _dbContext.SaveChangesAsync();

            // In development, log the token for testing
            if (_configuration.GetValue<bool>("DevelopmentMode", true))
            {
                Console.WriteLine($"[DEVELOPMENT] Password reset token for {user.Email}: {token}");
                Console.WriteLine($"[DEVELOPMENT] Reset link: http://localhost:3000/reset-password?token={token}");
            }

            return Ok(new { 
                message = "If an account with this email exists, a password reset link has been sent.",
                // Only include token in development
                developmentToken = _configuration.GetValue<bool>("DevelopmentMode", true) ? token : null
            });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            // Validate passwords match
            if (request.NewPassword != request.ConfirmPassword)
            {
                return BadRequest(new { message = "Passwords do not match." });
            }

            // Find the reset token
            var resetToken = await _dbContext.PasswordResetTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == request.Token);

            if (resetToken == null)
            {
                return BadRequest(new { message = "Invalid reset token." });
            }

            // Check if token is expired
            if (resetToken.ExpiresAt < DateTime.UtcNow)
            {
                return BadRequest(new { message = "Reset token has expired." });
            }

            // Check if token is already used
            if (resetToken.IsUsed)
            {
                return BadRequest(new { message = "Reset token has already been used." });
            }

            // Verify user is Admin
            if (resetToken.User.Role != Role.Admin)
            {
                return BadRequest(new { message = "Password reset is only available for Admin accounts." });
            }

            // Update password
            resetToken.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            resetToken.User.UpdatedAt = DateTime.UtcNow;

            // Mark token as used
            resetToken.IsUsed = true;
            resetToken.UsedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "Password reset successfully. You can now login with your new password." });
        }
    }
}
