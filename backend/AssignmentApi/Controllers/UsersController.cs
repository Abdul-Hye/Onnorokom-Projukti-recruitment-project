using System;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Models;
using AssignmentApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserService _userService;

        public UsersController(ApplicationDbContext dbContext, UserService userService)
        {
            _dbContext = dbContext;
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] int? numericId = null)
        {
            var query = _dbContext.Users.AsQueryable();

            if (numericId.HasValue)
            {
                query = query.Where(u => u.NumericId == numericId.Value);
            }

            var users = await query
                .Select(u => new
                {
                    u.Id,
                    u.NumericId,
                    u.Email,
                    u.FullName,
                    u.Role,
                    u.IsActive,
                    u.CreatedAt
                })
                .ToListAsync();
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] RegisterRequest request)
        {
            try
            {
                var user = await _userService.CreateUserAsync(request);
                return CreatedAtAction(nameof(GetUsers), new { id = user.Id }, new
                {
                    user.Id,
                    user.NumericId,
                    user.Email,
                    user.FullName,
                    user.Role,
                    user.IsActive,
                    user.CreatedAt
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UserUpdateRequest request)
        {
            var user = await _userService.UpdateUserAsync(id, request);
            if (user == null)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var success = await _userService.DeleteUserAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("teachers")]
        public async Task<IActionResult> GetTeachers()
        {
            var teachers = await _dbContext.Users
                .Where(u => u.Role == Role.Teacher && u.IsActive)
                .Select(u => new { u.Id, u.NumericId, u.FullName, u.Email })
                .ToListAsync();
            return Ok(teachers);
        }

        [HttpGet("students")]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _dbContext.Users
                .Where(u => u.Role == Role.Student && u.IsActive)
                .Select(u => new { u.Id, u.NumericId, u.FullName, u.Email })
                .ToListAsync();
            return Ok(students);
        }

        [HttpGet("suggest-email")]
        public async Task<IActionResult> SuggestEmail([FromQuery] Role role)
        {
            var email = await _userService.SuggestEmailAsync(role);
            return Ok(new { email });
        }

        [HttpGet("generate-password")]
        public IActionResult GeneratePassword()
        {
            var password = _userService.GenerateSecurePassword();
            return Ok(new { password });
        }
    }
}
