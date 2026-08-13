using System;
using System.Security.Claims;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;

namespace AssignmentApi.Controllers
{
    [ApiController]
    [Route("api/teacher")]
    public class TeacherController : ControllerBase
    {
        private readonly TeacherService _teacherService;
        private readonly ApplicationDbContext _dbContext;

        public TeacherController(TeacherService teacherService, ApplicationDbContext dbContext)
        {
            _teacherService = teacherService;
            _dbContext = dbContext;
        }

        [HttpGet("my-courses")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetMyCourses()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var teacherId = Guid.Parse(userIdClaim);
            var result = await _teacherService.GetTeacherCoursesAsync(teacherId);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet("my-batches")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetMyBatches()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var teacherId = Guid.Parse(userIdClaim);
            var result = await _teacherService.GetTeacherBatchesAsync(teacherId);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet("assignments")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetTeacherAssignments()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var teacherId = Guid.Parse(userIdClaim);
            var assignments = await _dbContext.Assignments
                .Include(a => a.Subject)
                .Include(a => a.Classroom)
                .Where(a => a.CreatedById == teacherId)
                .Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.Description,
                    a.Deadline,
                    a.MaxMarks,
                    Status = a.Status.ToString(),
                    a.SubjectId,
                    SubjectName = a.Subject.Name,
                    SubjectCode = a.Subject.Code,
                    a.ClassroomId,
                    ClassroomName = a.Classroom.Name,
                    a.CreatedAt,
                    a.UpdatedAt
                })
                .ToListAsync();
            return Ok(assignments);
        }

        [HttpGet("dashboard")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetDashboard()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var teacherId = Guid.Parse(userIdClaim);
            var result = await _teacherService.GetTeacherDashboardAsync(teacherId);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
    }
}
