using System;
using System.Security.Claims;
using System.Threading.Tasks;
using AssignmentApi.Dtos;
using AssignmentApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace AssignmentApi.Controllers
{
    [ApiController]
    [Route("api/teacher-assignments")]
    public class TeacherAssignmentsController : ControllerBase
    {
        private readonly TeacherAssignmentService _teacherAssignmentService;

        public TeacherAssignmentsController(TeacherAssignmentService teacherAssignmentService)
        {
            _teacherAssignmentService = teacherAssignmentService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetTeacherAssignments()
        {
            var assignments = await _teacherAssignmentService.GetAllTeacherAssignmentsAsync();
            return Ok(assignments);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTeacherAssignment([FromBody] TeacherAssignmentCreateRequest request)
        {
            try
            {
                var assignment = await _teacherAssignmentService.CreateTeacherAssignmentAsync(request);
                return CreatedAtAction(nameof(GetTeacherAssignments), new { id = assignment.Id }, new
                {
                    assignment.Id,
                    assignment.TeacherId,
                    assignment.SubjectId,
                    assignment.ClassroomId,
                    assignment.AssignedAt,
                    assignment.IsActive
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTeacherAssignment(Guid id)
        {
            var success = await _teacherAssignmentService.DeleteTeacherAssignmentAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("teacher/{teacherId}")]
        public async Task<IActionResult> GetTeacherAssignmentsByTeacher(Guid teacherId)
        {
            var result = await _teacherAssignmentService.GetTeacherAssignmentsByTeacherAsync(teacherId);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet("subject/{subjectId}")]
        public async Task<IActionResult> GetTeacherAssignmentsBySubject(Guid subjectId)
        {
            var result = await _teacherAssignmentService.GetTeacherAssignmentsBySubjectAsync(subjectId);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet("my-assignments")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetMyTeacherAssignments()
        {
            var userIdClaim = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier) ?? 
                            User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var teacherId = Guid.Parse(userIdClaim);
            
            var result = await _teacherAssignmentService.GetTeacherAssignmentsByTeacherAsync(teacherId);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet("my-courses")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyCourses()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? 
                            User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            var studentId = Guid.Parse(userIdClaim);
            
            var enrollments = await _teacherAssignmentService.GetEnrollmentsByStudentAsync(studentId);
            if (enrollments == null)
            {
                return Ok(new List<object>());
            }
            return Ok(enrollments);
        }
    }
}
