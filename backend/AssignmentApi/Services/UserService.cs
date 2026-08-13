using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Models;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext _dbContext;

        public UserService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await _dbContext.Users.FindAsync(id);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbContext.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<User> CreateUserAsync(RegisterRequest request)
        {
            if (await EmailExistsAsync(request.Email))
            {
                throw new InvalidOperationException("Email is already taken.");
            }

            var numericId = await GenerateNextNumericIdAsync(request.Role);

            var user = new User
            {
                Id = Guid.NewGuid(),
                NumericId = numericId,
                Email = request.Email,
                FullName = request.FullName,
                Role = request.Role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
            return user;
        }

        private async Task<int> GenerateNextNumericIdAsync(Role role)
        {
            int baseNumber = role switch
            {
                Role.Admin => 10000,
                Role.Teacher => 20000,
                Role.Student => 30000,
                _ => 0
            };

            var maxNumericId = await _dbContext.Users
                .Where(u => u.Role == role)
                .MaxAsync(u => (int?)u.NumericId) ?? baseNumber;

            return maxNumericId + 1;
        }

        public async Task<User?> UpdateUserAsync(Guid id, UserUpdateRequest request)
        {
            var user = await GetUserByIdAsync(id);
            if (user == null)
            {
                return null;
            }

            user.FullName = request.FullName;
            user.Role = request.Role;
            user.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(request.Password))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            }

            await _dbContext.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeactivateUserAsync(Guid id)
        {
            var user = await GetUserByIdAsync(id);
            if (user == null)
            {
                return false;
            }

            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            var user = await GetUserByIdAsync(id);
            if (user == null)
            {
                return false;
            }

            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<string> SuggestEmailAsync(Role role)
        {
            const string domain = "assignmentportal.local";
            string prefix = role.ToString().ToLower();
            int counter = 1;

            while (true)
            {
                string email = $"{prefix}{counter:D3}@{domain}";
                if (!await EmailExistsAsync(email))
                {
                    return email;
                }
                counter++;
            }
        }

        public string GenerateSecurePassword()
        {
            const string upperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lowerChars = "abcdefghijklmnopqrstuvwxyz";
            const string digitChars = "0123456789";
            const string specialChars = "!@#$%^&*()_-+=<>?";

            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[12];
            rng.GetBytes(bytes);

            var chars = new char[12];
            chars[0] = upperChars[bytes[0] % upperChars.Length];
            chars[1] = lowerChars[bytes[1] % lowerChars.Length];
            chars[2] = digitChars[bytes[2] % digitChars.Length];
            chars[3] = specialChars[bytes[3] % specialChars.Length];

            for (int i = 4; i < 12; i++)
            {
                string allChars = upperChars + lowerChars + digitChars + specialChars;
                chars[i] = allChars[bytes[i] % allChars.Length];
            }

            // Shuffle the password
            for (int i = 11; i > 0; i--)
            {
                int j = bytes[i] % (i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }

            return new string(chars);
        }
    }
}
