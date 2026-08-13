using System;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Services
{
    public class TeacherService
    {
        private readonly ApplicationDbContext _dbContext;

        public TeacherService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<object> GetTeacherCoursesAsync(Guid teacherId)
        {
            var teacher = await _dbContext.Users.FindAsync(teacherId);
            if (teacher == null || teacher.Role != Role.Teacher)
            {
                return null;
            }

            var courses = await _dbContext.TeacherAssignments
                .Where(ta => ta.TeacherId == teacherId && ta.IsActive)
                .Select(ta => new
                {
                    SubjectId = ta.SubjectId,
                    SubjectName = ta.Subject.Name,
                    SubjectCode = ta.Subject.Code,
                    SubjectDescription = ta.Subject.Description,
                    ClassroomId = ta.ClassroomId,
                    ClassroomName = ta.Classroom.Name,
                    AssignedAt = ta.AssignedAt
                })
                .ToListAsync();

            return new
            {
                TeacherId = teacher.Id,
                TeacherName = teacher.FullName,
                Courses = courses
            };
        }

        public async Task<object> GetTeacherBatchesAsync(Guid teacherId)
        {
            var teacher = await _dbContext.Users.FindAsync(teacherId);
            if (teacher == null || teacher.Role != Role.Teacher)
            {
                return null;
            }

            var batches = await _dbContext.TeacherAssignments
                .Where(ta => ta.TeacherId == teacherId && ta.IsActive)
                .Select(ta => new
                {
                    ClassroomId = ta.ClassroomId,
                    ClassroomName = ta.Classroom.Name,
                    ClassroomDescription = ta.Classroom.Description,
                    SubjectId = ta.SubjectId,
                    SubjectName = ta.Subject.Name,
                    AssignedAt = ta.AssignedAt
                })
                .ToListAsync();

            return new
            {
                TeacherId = teacher.Id,
                TeacherName = teacher.FullName,
                Batches = batches
            };
        }

        public async Task<object> GetTeacherDashboardAsync(Guid teacherId)
        {
            var teacher = await _dbContext.Users.FindAsync(teacherId);
            if (teacher == null || teacher.Role != Role.Teacher)
            {
                return null;
            }

            var totalAssignments = await _dbContext.Assignments
                .CountAsync(a => a.CreatedById == teacherId);

            var publishedAssignments = await _dbContext.Assignments
                .CountAsync(a => a.CreatedById == teacherId && a.Status == AssignmentStatus.Published);

            var draftAssignments = await _dbContext.Assignments
                .CountAsync(a => a.CreatedById == teacherId && a.Status == AssignmentStatus.Draft);

            var totalCourses = await _dbContext.TeacherAssignments
                .CountAsync(ta => ta.TeacherId == teacherId && ta.IsActive);

            var totalBatches = await _dbContext.TeacherAssignments
                .Where(ta => ta.TeacherId == teacherId && ta.IsActive)
                .Select(ta => ta.ClassroomId)
                .Distinct()
                .CountAsync();

            return new
            {
                TeacherId = teacher.Id,
                TeacherName = teacher.FullName,
                totalAssignments,
                publishedAssignments,
                draftAssignments,
                totalCourses,
                totalBatches
            };
        }
    }
}
