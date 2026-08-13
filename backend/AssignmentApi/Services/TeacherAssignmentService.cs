using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Services
{
    public class TeacherAssignmentService
    {
        private readonly ApplicationDbContext _dbContext;

        public TeacherAssignmentService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TeacherAssignment?> GetTeacherAssignmentByIdAsync(Guid id)
        {
            return await _dbContext.TeacherAssignments.FindAsync(id);
        }

        public async Task<bool> TeacherAssignmentExistsAsync(Guid teacherId, Guid subjectId, Guid classroomId)
        {
            return await _dbContext.TeacherAssignments
                .AnyAsync(ta => ta.TeacherId == teacherId && ta.SubjectId == subjectId && ta.ClassroomId == classroomId && ta.IsActive);
        }

        public async Task<TeacherAssignment> CreateTeacherAssignmentAsync(TeacherAssignmentCreateRequest request)
        {
            var teacher = await _dbContext.Users.FindAsync(request.TeacherId);
            if (teacher == null)
            {
                throw new InvalidOperationException("Teacher not found.");
            }

            if (teacher.Role != Role.Teacher)
            {
                throw new InvalidOperationException("User is not a teacher.");
            }

            if (!teacher.IsActive)
            {
                throw new InvalidOperationException("Teacher is not active.");
            }

            var subject = await _dbContext.Subjects.FindAsync(request.SubjectId);
            if (subject == null)
            {
                throw new InvalidOperationException("Subject not found.");
            }

            if (!subject.IsActive)
            {
                throw new InvalidOperationException("Subject is not active.");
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

            if (await TeacherAssignmentExistsAsync(request.TeacherId, request.SubjectId, request.ClassroomId))
            {
                throw new InvalidOperationException("Teacher is already assigned to this course and batch.");
            }

            var teacherAssignment = new TeacherAssignment
            {
                Id = Guid.NewGuid(),
                TeacherId = request.TeacherId,
                SubjectId = request.SubjectId,
                ClassroomId = request.ClassroomId,
                AssignedAt = DateTime.UtcNow,
                IsActive = true
            };

            _dbContext.TeacherAssignments.Add(teacherAssignment);
            await _dbContext.SaveChangesAsync();
            return teacherAssignment;
        }

        public async Task<bool> DeleteTeacherAssignmentAsync(Guid id)
        {
            var teacherAssignment = await GetTeacherAssignmentByIdAsync(id);
            if (teacherAssignment == null)
            {
                return false;
            }

            _dbContext.TeacherAssignments.Remove(teacherAssignment);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<object> GetAllTeacherAssignmentsAsync()
        {
            var assignments = await _dbContext.TeacherAssignments
                .Where(ta => ta.IsActive)
                .Select(ta => new
                {
                    AssignmentId = ta.Id,
                    TeacherId = ta.TeacherId,
                    TeacherFullName = ta.Teacher.FullName,
                    TeacherEmail = ta.Teacher.Email,
                    SubjectId = ta.SubjectId,
                    SubjectName = ta.Subject.Name,
                    SubjectCode = ta.Subject.Code,
                    ClassroomId = ta.ClassroomId,
                    ClassroomName = ta.Classroom.Name,
                    ta.AssignedAt
                })
                .ToListAsync();

            return assignments;
        }

        public async Task<object> GetTeacherAssignmentsByTeacherAsync(Guid teacherId)
        {
            if (teacherId == Guid.Empty)
            {
                return null;
            }

            var teacher = await _dbContext.Users.FindAsync(teacherId);
            if (teacher == null)
            {
                return null;
            }

            var assignments = await _dbContext.TeacherAssignments
                .Where(ta => ta.TeacherId == teacherId && ta.IsActive)
                .Select(ta => new
                {
                    AssignmentId = ta.Id,
                    SubjectId = ta.Subject.Id,
                    SubjectName = ta.Subject.Name,
                    SubjectCode = ta.Subject.Code,
                    ClassroomId = ta.Classroom.Id,
                    ClassroomName = ta.Classroom.Name,
                    ta.AssignedAt
                })
                .ToListAsync();

            return new
            {
                TeacherId = teacher.Id,
                TeacherName = teacher.FullName,
                Assignments = assignments
            };
        }

        public async Task<object> GetTeacherAssignmentsBySubjectAsync(Guid subjectId)
        {
            var subject = await _dbContext.Subjects.FindAsync(subjectId);
            if (subject == null)
            {
                return null;
            }

            var assignments = await _dbContext.TeacherAssignments
                .Where(ta => ta.SubjectId == subjectId && ta.IsActive)
                .Select(ta => new
                {
                    AssignmentId = ta.Id,
                    TeacherId = ta.Teacher.Id,
                    TeacherFullName = ta.Teacher.FullName,
                    TeacherEmail = ta.Teacher.Email,
                    ClassroomId = ta.Classroom.Id,
                    ClassroomName = ta.Classroom.Name,
                    ta.AssignedAt
                })
                .ToListAsync();

            return new
            {
                SubjectId = subject.Id,
                SubjectName = subject.Name,
                Assignments = assignments
            };
        }

        public async Task<object> GetEnrollmentsByStudentAsync(Guid studentId)
        {
            var student = await _dbContext.Users.FindAsync(studentId);
            if (student == null)
            {
                return new
                {
                    StudentId = studentId,
                    StudentName = "Unknown",
                    Courses = new List<object>()
                };
            }

            var studentEnrollments = await _dbContext.Enrollments
                .Where(e => e.StudentId == studentId && e.IsActive)
                .Include(e => e.Classroom)
                .ToListAsync();

            var courses = new List<object>();

            foreach (var enrollment in studentEnrollments)
            {
                var teacherAssignments = await _dbContext.TeacherAssignments
                    .Where(ta => ta.ClassroomId == enrollment.ClassroomId && ta.IsActive)
                    .Include(ta => ta.Subject)
                    .Include(ta => ta.Teacher)
                    .ToListAsync();

                foreach (var ta in teacherAssignments)
                {
                    courses.Add(new
                    {
                        ClassroomId = enrollment.ClassroomId,
                        ClassroomName = enrollment.Classroom.Name,
                        SubjectId = ta.SubjectId,
                        SubjectName = ta.Subject.Name,
                        SubjectCode = ta.Subject.Code,
                        TeacherId = ta.TeacherId,
                        TeacherName = ta.Teacher.FullName
                    });
                }
            }

            return new
            {
                StudentId = student.Id,
                StudentName = student.FullName,
                Courses = courses
            };
        }
    }
}
