using System;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public AdminController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var totalUsers = await _dbContext.Users.CountAsync();
            var totalStudents = await _dbContext.Users.CountAsync(u => u.Role == Role.Student);
            var totalTeachers = await _dbContext.Users.CountAsync(u => u.Role == Role.Teacher);
            var totalAdmins = await _dbContext.Users.CountAsync(u => u.Role == Role.Admin);
            var totalBatches = await _dbContext.Classrooms.CountAsync();
            var totalCourses = await _dbContext.Subjects.CountAsync();
            var totalEnrollments = await _dbContext.Enrollments.CountAsync();
            var totalTeacherAssignments = await _dbContext.TeacherAssignments.CountAsync();

            return Ok(new
            {
                totalUsers,
                totalStudents,
                totalTeachers,
                totalAdmins,
                totalBatches,
                totalCourses,
                totalEnrollments,
                totalTeacherAssignments
            });
        }

        // Classroom status management
        [HttpPatch("classrooms/{id}/status")]
        public async Task<IActionResult> UpdateClassroomStatus(Guid id, [FromBody] StatusUpdateRequest request)
        {
            var classroom = await _dbContext.Classrooms.FindAsync(id);
            if (classroom == null)
            {
                return NotFound(new { message = "Classroom not found." });
            }

            classroom.IsActive = request.IsActive;
            classroom.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            return Ok(new { id = classroom.Id, name = classroom.Name, isActive = classroom.IsActive });
        }

        // Course/Subject status management
        [HttpPatch("courses/{id}/status")]
        public async Task<IActionResult> UpdateCourseStatus(Guid id, [FromBody] StatusUpdateRequest request)
        {
            var subject = await _dbContext.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound(new { message = "Course not found." });
            }

            subject.IsActive = request.IsActive;
            subject.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            return Ok(new { id = subject.Id, name = subject.Name, isActive = subject.IsActive });
        }

        // Teacher status management
        [HttpPatch("teachers/{id}/status")]
        public async Task<IActionResult> UpdateTeacherStatus(Guid id, [FromBody] StatusUpdateRequest request)
        {
            var user = await _dbContext.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Teacher not found." });
            }

            if (user.Role != Role.Teacher)
            {
                return BadRequest(new { message = "User is not a teacher." });
            }

            user.IsActive = request.IsActive;
            user.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            return Ok(new { id = user.Id, numericId = user.NumericId, fullName = user.FullName, isActive = user.IsActive });
        }

        // Get all classrooms with status
        [HttpGet("classrooms")]
        public async Task<IActionResult> GetAllClassrooms()
        {
            var classrooms = await _dbContext.Classrooms
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.IsActive,
                    c.CreatedAt,
                    c.UpdatedAt
                })
                .ToListAsync();
            return Ok(classrooms);
        }

        // Get all courses with status
        [HttpGet("courses")]
        public async Task<IActionResult> GetAllCourses()
        {
            var subjects = await _dbContext.Subjects
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Code,
                    s.Description,
                    s.IsActive,
                    s.CreatedAt,
                    s.UpdatedAt
                })
                .ToListAsync();
            return Ok(subjects);
        }

        // Get all teachers with status
        [HttpGet("teachers")]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = await _dbContext.Users
                .Where(u => u.Role == Role.Teacher)
                .Select(u => new
                {
                    u.Id,
                    u.NumericId,
                    u.FullName,
                    u.Email,
                    u.IsActive,
                    u.CreatedAt,
                    u.UpdatedAt
                })
                .ToListAsync();
            return Ok(teachers);
        }
    }

    public class StatusUpdateRequest
    {
        public bool IsActive { get; set; }
    }
}
