using System;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Services
{
    public class ClassroomService
    {
        private readonly ApplicationDbContext _dbContext;

        public ClassroomService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Classroom?> GetClassroomByIdAsync(Guid id)
        {
            return await _dbContext.Classrooms.FindAsync(id);
        }

        public async Task<bool> ClassroomNameExistsAsync(string name)
        {
            return await _dbContext.Classrooms.AnyAsync(c => c.Name == name);
        }

        public async Task<Classroom> CreateClassroomAsync(ClassroomCreateRequest request)
        {
            if (await ClassroomNameExistsAsync(request.Name))
            {
                throw new InvalidOperationException("Classroom name already exists.");
            }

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
            return classroom;
        }

        public async Task<Classroom?> UpdateClassroomAsync(Guid id, ClassroomUpdateRequest request)
        {
            var classroom = await GetClassroomByIdAsync(id);
            if (classroom == null)
            {
                return null;
            }

            if (request.Name != classroom.Name && await ClassroomNameExistsAsync(request.Name))
            {
                throw new InvalidOperationException("Classroom name already exists.");
            }

            classroom.Name = request.Name;
            classroom.Description = request.Description;
            classroom.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return classroom;
        }

        public async Task<bool> DeactivateClassroomAsync(Guid id)
        {
            var classroom = await GetClassroomByIdAsync(id);
            if (classroom == null)
            {
                return false;
            }

            classroom.IsActive = false;
            classroom.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteClassroomAsync(Guid id)
        {
            var classroom = await GetClassroomByIdAsync(id);
            if (classroom == null)
            {
                return false;
            }

            _dbContext.Classrooms.Remove(classroom);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<object> GetClassroomStudentsAsync(Guid classroomId)
        {
            var classroom = await GetClassroomByIdAsync(classroomId);
            if (classroom == null)
            {
                return null;
            }

            var students = await _dbContext.Enrollments
                .Where(e => e.ClassroomId == classroomId && e.IsActive)
                .Select(e => new
                {
                    e.Student.Id,
                    e.Student.FullName,
                    e.Student.Email,
                    e.EnrolledAt
                })
                .ToListAsync();

            return new
            {
                ClassroomId = classroom.Id,
                ClassroomName = classroom.Name,
                Students = students
            };
        }
    }
}
