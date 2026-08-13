using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Models;
using AssignmentApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;

namespace AssignmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly AssignmentService _assignmentService;

        public AssignmentsController(ApplicationDbContext dbContext, AssignmentService assignmentService)
        {
            _dbContext = dbContext;
            _assignmentService = assignmentService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> GetAssignments()
        {
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var userId = Guid.Parse(userIdClaim);

            IQueryable<Assignment> query = _dbContext.Assignments
                .Include(a => a.Subject)
                .Include(a => a.Classroom)
                .Include(a => a.CreatedBy);

            if (userRole == Role.Teacher.ToString())
            {
                query = query.Where(a => a.CreatedById == userId);
            }

            var assignments = await query.Select(a => new AssignmentResponse
            {
                Id = a.Id,
                Title = a.Title,
                Description = a.Description,
                Deadline = a.Deadline,
                MaxMarks = a.MaxMarks,
                Status = a.Status.ToString(),
                SubjectId = a.SubjectId,
                SubjectName = a.Subject.Name,
                ClassroomId = a.ClassroomId,
                ClassroomName = a.Classroom.Name,
                CreatedById = a.CreatedById,
                CreatedByName = a.CreatedBy.FullName,
                CreatedAt = a.CreatedAt,
                IsDeadlinePassed = a.Deadline <= DateTime.UtcNow
            }).ToListAsync();

            return Ok(assignments);
        }

        [HttpGet("student")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentAssignments()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var studentId = Guid.Parse(userIdClaim);

            var assignments = await _dbContext.Assignments
                .Include(a => a.Subject)
                .Include(a => a.Classroom)
                .Include(a => a.CreatedBy)
                .Where(a => a.Status == AssignmentStatus.Published)
                .Where(a => _dbContext.Enrollments
                    .Any(e => e.StudentId == studentId 
                           && e.ClassroomId == a.ClassroomId 
                           && e.IsActive))
                .Select(a => new AssignmentResponse
                {
                    Id = a.Id,
                    Title = a.Title,
                    Description = a.Description,
                    Deadline = a.Deadline,
                    MaxMarks = a.MaxMarks,
                    Status = a.Status.ToString(),
                    SubjectId = a.SubjectId,
                    SubjectName = a.Subject.Name,
                    ClassroomId = a.ClassroomId,
                    ClassroomName = a.Classroom.Name,
                    CreatedById = a.CreatedById,
                    CreatedByName = a.CreatedBy.FullName,
                    CreatedAt = a.CreatedAt,
                    IsDeadlinePassed = a.Deadline <= DateTime.UtcNow
                }).ToListAsync();

            return Ok(assignments);
        }

        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> CreateAssignment([FromBody] AssignmentCreateRequest request)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var teacherId = Guid.Parse(userIdClaim);
            
            try
            {
                var assignment = await _assignmentService.CreateAssignmentAsync(teacherId, request);
                return CreatedAtAction(nameof(GetAssignmentById), new { id = assignment.Id }, new AssignmentResponse
                {
                    Id = assignment.Id,
                    Title = assignment.Title,
                    Description = assignment.Description,
                    Deadline = assignment.Deadline,
                    MaxMarks = assignment.MaxMarks,
                    Status = assignment.Status.ToString(),
                    SubjectId = assignment.SubjectId,
                    SubjectName = (await _dbContext.Subjects.FindAsync(assignment.SubjectId))?.Name ?? "",
                    ClassroomId = assignment.ClassroomId,
                    ClassroomName = (await _dbContext.Classrooms.FindAsync(assignment.ClassroomId))?.Name ?? "",
                    CreatedById = assignment.CreatedById,
                    CreatedByName = (await _dbContext.Users.FindAsync(assignment.CreatedById))?.FullName ?? "",
                    CreatedAt = assignment.CreatedAt,
                    IsDeadlinePassed = assignment.Deadline <= DateTime.UtcNow
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetAssignmentById(Guid id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var userId = Guid.Parse(userIdClaim);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            var assignment = await _assignmentService.GetAssignmentByIdAsync(id);
            if (assignment == null)
            {
                return NotFound();
            }

            if (userRole == Role.Teacher.ToString() && assignment.CreatedById != userId)
            {
                return Forbid();
            }

            if (userRole == Role.Student.ToString())
            {
                if (assignment.Status != AssignmentStatus.Published)
                {
                    return Forbid();
                }
                var isEnrolled = await _dbContext.Enrollments
                    .AnyAsync(e => e.StudentId == userId && e.ClassroomId == assignment.ClassroomId && e.IsActive);
                if (!isEnrolled)
                {
                    return Forbid();
                }
            }

            return Ok(new AssignmentResponse
            {
                Id = assignment.Id,
                Title = assignment.Title,
                Description = assignment.Description,
                Deadline = assignment.Deadline,
                MaxMarks = assignment.MaxMarks,
                Status = assignment.Status.ToString(),
                SubjectId = assignment.SubjectId,
                SubjectName = assignment.Subject?.Name ?? "",
                ClassroomId = assignment.ClassroomId,
                ClassroomName = assignment.Classroom?.Name ?? "",
                CreatedById = assignment.CreatedById,
                CreatedByName = assignment.CreatedBy?.FullName ?? "",
                CreatedAt = assignment.CreatedAt,
                IsDeadlinePassed = assignment.Deadline <= DateTime.UtcNow
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> UpdateAssignment(Guid id, [FromBody] AssignmentUpdateRequest request)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var teacherId = Guid.Parse(userIdClaim);
            
            try
            {
                await _assignmentService.UpdateAssignmentAsync(id, teacherId, request);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("deadline has passed"))
                {
                    return Conflict(new { message = ex.Message });
                }
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> DeleteAssignment(Guid id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var teacherId = Guid.Parse(userIdClaim);
            
            try
            {
                var success = await _assignmentService.DeleteAssignmentAsync(id, teacherId);
                if (!success)
                {
                    return NotFound();
                }
                return NoContent();
            }
            catch (InvalidOperationException)
            {
                return Conflict(new { message = "Cannot delete assignment with existing submissions." });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPost("{id}/publish")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> PublishAssignment(Guid id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var teacherId = Guid.Parse(userIdClaim);
            
            try
            {
                var success = await _assignmentService.PublishAssignmentAsync(id, teacherId);
                if (!success)
                {
                    return NotFound();
                }
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpGet("{id}/submissions")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetAssignmentSubmissions(Guid id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var teacherId = Guid.Parse(userIdClaim);
            
            try
            {
                var result = await _assignmentService.GetAssignmentSubmissionsAsync(id, teacherId);
                if (result == null)
                {
                    return NotFound();
                }
                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
