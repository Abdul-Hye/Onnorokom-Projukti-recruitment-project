using System;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Controllers
{
    [ApiController]
    [Route("api/classrooms")]
    [Authorize(Roles = "Admin")]
    public class ClassroomsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ClassroomService _classroomService;

        public ClassroomsController(ApplicationDbContext dbContext, ClassroomService classroomService)
        {
            _dbContext = dbContext;
            _classroomService = classroomService;
        }

        [HttpGet]
        public async Task<IActionResult> GetClassrooms()
        {
            var classrooms = await _dbContext.Classrooms
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.IsActive,
                    c.CreatedAt
                })
                .ToListAsync();
            return Ok(classrooms);
        }

        [HttpPost]
        public async Task<IActionResult> CreateClassroom([FromBody] ClassroomCreateRequest request)
        {
            try
            {
                var classroom = await _classroomService.CreateClassroomAsync(request);
                return CreatedAtAction(nameof(GetClassrooms), new { id = classroom.Id }, new
                {
                    classroom.Id,
                    classroom.Name,
                    classroom.Description,
                    classroom.IsActive,
                    classroom.CreatedAt
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClassroom(Guid id, [FromBody] ClassroomUpdateRequest request)
        {
            try
            {
                var classroom = await _classroomService.UpdateClassroomAsync(id, request);
                if (classroom == null)
                {
                    return NotFound();
                }
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClassroom(Guid id)
        {
            var success = await _classroomService.DeleteClassroomAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("{id}/students")]
        public async Task<IActionResult> GetClassroomStudents(Guid id)
        {
            var result = await _classroomService.GetClassroomStudentsAsync(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
    }
}
