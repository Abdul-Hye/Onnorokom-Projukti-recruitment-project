using System;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Models;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(ApplicationDbContext dbContext)
        {
            await dbContext.Database.MigrateAsync();

            if (await dbContext.Users.AnyAsync())
            {
                return;
            }

            var classroom = new Classroom
            {
                Id = Guid.NewGuid(),
                Name = "Class 10A",
                Description = "Science Section A",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var subject = new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Programming Fundamentals",
                Code = "CSE110",
                Description = "Introduction to programming",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var admin = new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@onnorokom.com",
                FullName = "Admin User",
                Role = Role.Admin,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var teacher = new User
            {
                Id = Guid.NewGuid(),
                Email = "teacher@onnorokom.com",
                FullName = "Math Teacher",
                Role = Role.Teacher,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Teacher123!"),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var student = new User
            {
                Id = Guid.NewGuid(),
                Email = "student@onnorokom.com",
                FullName = "Student One",
                Role = Role.Student,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var teacherAssignment = new TeacherAssignment
            {
                Id = Guid.NewGuid(),
                TeacherId = teacher.Id,
                SubjectId = subject.Id,
                ClassroomId = classroom.Id,
                AssignedAt = DateTime.UtcNow,
                IsActive = true
            };

            var enrollment = new Enrollment
            {
                Id = Guid.NewGuid(),
                StudentId = student.Id,
                ClassroomId = classroom.Id,
                EnrolledAt = DateTime.UtcNow,
                IsActive = true
            };

            dbContext.Classrooms.Add(classroom);
            dbContext.Subjects.Add(subject);
            dbContext.Users.AddRange(admin, teacher, student);
            dbContext.TeacherAssignments.Add(teacherAssignment);
            dbContext.Enrollments.Add(enrollment);

            await dbContext.SaveChangesAsync();
        }
    }
}
