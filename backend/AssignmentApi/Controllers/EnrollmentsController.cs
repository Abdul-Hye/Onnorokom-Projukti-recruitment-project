using System;
using System.Threading.Tasks;
using AssignmentApi.Dtos;
using AssignmentApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentApi.Controllers
{
    [ApiController]
    [Route("api/enrollments")]
    [Authorize(Roles = "Admin")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly EnrollmentService _enrollmentService;

        public EnrollmentsController(EnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEnrollments()
        {
            var enrollments = await _enrollmentService.GetAllEnrollmentsAsync();
            return Ok(enrollments);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEnrollment([FromBody] EnrollmentCreateRequest request)
        {
            try
            {
                var enrollment = await _enrollmentService.CreateEnrollmentAsync(request);
                return CreatedAtAction(nameof(GetEnrollments), new { id = enrollment.Id }, new
                {
                    enrollment.Id,
                    enrollment.StudentId,
                    enrollment.ClassroomId,
                    enrollment.EnrolledAt,
                    enrollment.IsActive
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(Guid id)
        {
            var success = await _enrollmentService.DeleteEnrollmentAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetEnrollmentsByStudent(Guid studentId)
        {
            var result = await _enrollmentService.GetEnrollmentsByStudentAsync(studentId);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet("classroom/{classroomId}")]
        public async Task<IActionResult> GetEnrollmentsByClassroom(Guid classroomId)
        {
            var result = await _enrollmentService.GetEnrollmentsByClassroomAsync(classroomId);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
    }
}
