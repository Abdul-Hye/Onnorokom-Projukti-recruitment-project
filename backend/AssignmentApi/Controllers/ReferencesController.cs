using System;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ReferencesController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public ReferencesController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("classrooms")]
        public async Task<IActionResult> GetClassrooms()
        {
            var classrooms = await _dbContext.Classrooms
                .Where(c => c.IsActive)
                .Select(c => new { c.Id, c.Name, c.Description })
                .ToListAsync();
            return Ok(classrooms);
        }

        [HttpPost("classrooms")]
        public async Task<IActionResult> CreateClassroom([FromBody] ClassroomCreateRequest request)
        {
            var classroom = new Classroom
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.Classrooms.Add(classroom);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetClassrooms), new { id = classroom.Id }, classroom);
        }

        [HttpGet("subjects")]
        public async Task<IActionResult> GetSubjects()
        {
            var subjects = await _dbContext.Subjects
                .Where(s => s.IsActive)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Code,
                    s.Description
                }).ToListAsync();
            return Ok(subjects);
        }

        [HttpPost("subjects")]
        public async Task<IActionResult> CreateSubject([FromBody] SubjectCreateRequest request)
        {
            var subject = new Subject
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Code = request.Code,
                Description = request.Description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Subjects.Add(subject);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSubjects), new { id = subject.Id }, subject);
        }

        [HttpPut("subjects/{id}")]
        public async Task<IActionResult> UpdateSubject(Guid id, [FromBody] SubjectUpdateRequest request)
        {
            var subject = await _dbContext.Subjects.FindAsync(id);
            if (subject == null)
                return NotFound();

            subject.Name = request.Name;
            subject.Code = request.Code;
            subject.Description = request.Description;
            subject.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
