using System;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Services
{
    public class EnrollmentService
    {
        private readonly ApplicationDbContext _dbContext;

        public EnrollmentService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Enrollment?> GetEnrollmentByIdAsync(Guid id)
        {
            return await _dbContext.Enrollments.FindAsync(id);
        }

        public async Task<bool> EnrollmentExistsAsync(Guid studentId, Guid classroomId)
        {
            return await _dbContext.Enrollments
                .AnyAsync(e => e.StudentId == studentId && e.ClassroomId == classroomId && e.IsActive);
        }

        public async Task<Enrollment> CreateEnrollmentAsync(EnrollmentCreateRequest request)
        {
            var student = await _dbContext.Users.FindAsync(request.StudentId);
            if (student == null)
            {
                throw new InvalidOperationException("Student not found.");
            }

            if (student.Role != Role.Student)
            {
                throw new InvalidOperationException("User is not a student.");
            }

            if (!student.IsActive)
            {
                throw new InvalidOperationException("Student is not active.");
            }

            var classroom = await _dbContext.Classrooms.FindAsync(request.ClassroomId);
            if (classroom == null)
            {
                throw new InvalidOperationException("Classroom not found.");
            }

            if (!classroom.IsActive)
            {
                throw new InvalidOperationException("Classroom is not active.");
            }

            if (await EnrollmentExistsAsync(request.StudentId, request.ClassroomId))
            {
                throw new InvalidOperationException("Student is already enrolled in this batch.");
            }

            var enrollment = new Enrollment
            {
                Id = Guid.NewGuid(),
                StudentId = request.StudentId,
                ClassroomId = request.ClassroomId,
                EnrolledAt = DateTime.UtcNow,
                IsActive = true
            };

            _dbContext.Enrollments.Add(enrollment);
            await _dbContext.SaveChangesAsync();
            return enrollment;
        }

        public async Task<bool> DeleteEnrollmentAsync(Guid id)
        {
            var enrollment = await GetEnrollmentByIdAsync(id);
            if (enrollment == null)
            {
                return false;
            }

            _dbContext.Enrollments.Remove(enrollment);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<object> GetEnrollmentsByStudentAsync(Guid studentId)
        {
            var student = await _dbContext.Users.FindAsync(studentId);
            if (student == null)
            {
                return null;
            }

            var enrollments = await _dbContext.Enrollments
                .Where(e => e.StudentId == studentId && e.IsActive)
                .Select(e => new
                {
                    EnrollmentId = e.Id,
                    ClassroomId = e.Classroom.Id,
                    ClassroomName = e.Classroom.Name,
                    ClassroomDescription = e.Classroom.Description,
                    e.EnrolledAt
                })
                .ToListAsync();

            return new
            {
                StudentId = student.Id,
                StudentName = student.FullName,
                Enrollments = enrollments
            };
        }

        public async Task<object> GetAllEnrollmentsAsync()
        {
            var enrollments = await _dbContext.Enrollments
                .Where(e => e.IsActive)
                .Select(e => new
                {
                    EnrollmentId = e.Id,
                    StudentId = e.StudentId,
                    StudentNumericId = e.Student.NumericId,
                    StudentFullName = e.Student.FullName,
                    StudentEmail = e.Student.Email,
                    ClassroomId = e.ClassroomId,
                    ClassroomName = e.Classroom.Name,
                    e.EnrolledAt
                })
                .ToListAsync();

            return enrollments;
        }

        public async Task<object> GetEnrollmentsByClassroomAsync(Guid classroomId)
        {
            if (classroomId == Guid.Empty)
            {
                return null;
            }

            var classroom = await _dbContext.Classrooms.FindAsync(classroomId);
            if (classroom == null)
            {
                return null;
            }

            var enrollments = await _dbContext.Enrollments
                .Where(e => e.ClassroomId == classroomId && e.IsActive)
                .Select(e => new
                {
                    EnrollmentId = e.Id,
                    StudentId = e.Student.Id,
                    StudentFullName = e.Student.FullName,
                    StudentEmail = e.Student.Email,
                    e.EnrolledAt
                })
                .ToListAsync();

            return new
            {
                ClassroomId = classroom.Id,
                ClassroomName = classroom.Name,
                Enrollments = enrollments
            };
        }
    }
}
