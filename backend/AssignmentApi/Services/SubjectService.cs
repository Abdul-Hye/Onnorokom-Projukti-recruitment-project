using System;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Services
{
    public class SubjectService
    {
        private readonly ApplicationDbContext _dbContext;

        public SubjectService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Subject?> GetSubjectByIdAsync(Guid id)
        {
            return await _dbContext.Subjects.FindAsync(id);
        }

        public async Task<bool> SubjectCodeExistsAsync(string code)
        {
            return await _dbContext.Subjects.AnyAsync(s => s.Code == code);
        }

        public async Task<Subject> CreateSubjectAsync(SubjectCreateRequest request)
        {
            if (!string.IsNullOrEmpty(request.Code) && await SubjectCodeExistsAsync(request.Code))
            {
                throw new InvalidOperationException("Subject code already exists.");
            }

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
            return subject;
        }

        public async Task<Subject?> UpdateSubjectAsync(Guid id, SubjectUpdateRequest request)
        {
            var subject = await GetSubjectByIdAsync(id);
            if (subject == null)
            {
                return null;
            }

            if (request.Code != subject.Code && !string.IsNullOrEmpty(request.Code) && await SubjectCodeExistsAsync(request.Code))
            {
                throw new InvalidOperationException("Subject code already exists.");
            }

            subject.Name = request.Name;
            subject.Code = request.Code;
            subject.Description = request.Description;
            subject.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return subject;
        }

        public async Task<bool> DeactivateSubjectAsync(Guid id)
        {
            var subject = await GetSubjectByIdAsync(id);
            if (subject == null)
            {
                return false;
            }

            subject.IsActive = false;
            subject.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteSubjectAsync(Guid id)
        {
            var subject = await GetSubjectByIdAsync(id);
            if (subject == null)
            {
                return false;
            }

            _dbContext.Subjects.Remove(subject);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
