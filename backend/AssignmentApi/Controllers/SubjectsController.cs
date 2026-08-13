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
    [Route("api/subjects")]
    [Authorize(Roles = "Admin")]
    public class SubjectsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly SubjectService _subjectService;

        public SubjectsController(ApplicationDbContext dbContext, SubjectService subjectService)
        {
            _dbContext = dbContext;
            _subjectService = subjectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetSubjects()
        {
            var subjects = await _dbContext.Subjects
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Code,
                    s.Description,
                    s.IsActive,
                    s.CreatedAt
                })
                .ToListAsync();
            return Ok(subjects);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSubject([FromBody] SubjectCreateRequest request)
        {
            try
            {
                var subject = await _subjectService.CreateSubjectAsync(request);
                return CreatedAtAction(nameof(GetSubjects), new { id = subject.Id }, new
                {
                    subject.Id,
                    subject.Name,
                    subject.Code,
                    subject.Description,
                    subject.IsActive,
                    subject.CreatedAt
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSubject(Guid id, [FromBody] SubjectUpdateRequest request)
        {
            try
            {
                var subject = await _subjectService.UpdateSubjectAsync(id, request);
                if (subject == null)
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
        public async Task<IActionResult> DeleteSubject(Guid id)
        {
            var success = await _subjectService.DeleteSubjectAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
