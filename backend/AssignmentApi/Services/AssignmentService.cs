using System;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Services
{
    public class AssignmentService
    {
        private readonly ApplicationDbContext _dbContext;

        public AssignmentService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Assignment?> GetAssignmentByIdAsync(Guid id)
        {
            return await _dbContext.Assignments
                .Include(a => a.Subject)
                .Include(a => a.Classroom)
                .Include(a => a.CreatedBy)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Assignment> CreateAssignmentAsync(Guid teacherId, AssignmentCreateRequest request)
        {
            var teacher = await _dbContext.Users.FindAsync(teacherId);
            if (teacher == null)
            {
                throw new InvalidOperationException("Teacher not found.");
            }

            if (!teacher.IsActive)
            {
                throw new InvalidOperationException("Teacher account is not active.");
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

            var isAssigned = await _dbContext.TeacherAssignments
                .AnyAsync(ta => ta.TeacherId == teacherId 
                              && ta.SubjectId == request.SubjectId 
                              && ta.ClassroomId == request.ClassroomId 
                              && ta.IsActive);

            if (!isAssigned)
            {
                throw new InvalidOperationException("You are not assigned to teach this course for this batch.");
            }

            if (request.MaxMarks <= 0)
            {
                throw new InvalidOperationException("Maximum marks must be greater than 0.");
            }

            // Convert deadline to UTC (assuming Bangladesh timezone)
            DateTime deadlineUtc;
            if (request.Deadline.Kind == DateTimeKind.Utc)
            {
                deadlineUtc = request.Deadline;
            }
            else
            {
                // Treat DateTimeKind.Unspecified as Bangladesh local time
                var bangladeshTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Bangladesh Standard Time");
                var localDeadline = DateTime.SpecifyKind(request.Deadline, DateTimeKind.Unspecified);
                deadlineUtc = TimeZoneInfo.ConvertTimeToUtc(localDeadline, bangladeshTimeZone);
            }

            var assignment = new Assignment
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                Deadline = deadlineUtc,
                MaxMarks = request.MaxMarks,
                Status = request.Status,
                SubjectId = request.SubjectId,
                ClassroomId = request.ClassroomId,
                CreatedById = teacherId,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Assignments.Add(assignment);
            await _dbContext.SaveChangesAsync();
            return assignment;
        }

        public async Task<Assignment?> UpdateAssignmentAsync(Guid id, Guid teacherId, AssignmentUpdateRequest request)
        {
            var assignment = await GetAssignmentByIdAsync(id);
            if (assignment == null)
            {
                return null;
            }

            if (assignment.CreatedById != teacherId)
            {
                throw new UnauthorizedAccessException("You can only update your own assignments.");
            }

            var isAssigned = await _dbContext.TeacherAssignments
                .AnyAsync(ta => ta.TeacherId == teacherId 
                              && ta.SubjectId == assignment.SubjectId 
                              && ta.ClassroomId == assignment.ClassroomId 
                              && ta.IsActive);

            if (!isAssigned)
            {
                throw new InvalidOperationException("You are no longer assigned to teach this course for this batch.");
            }

            if (request.MaxMarks <= 0)
            {
                throw new InvalidOperationException("Maximum marks must be greater than 0.");
            }

            // Check if assignment deadline has passed
            if (assignment.Deadline <= DateTime.UtcNow)
            {
                throw new InvalidOperationException("Assignment cannot be edited because its deadline has passed.");
            }

            // Convert deadline to UTC (assuming Bangladesh timezone)
            DateTime deadlineUtc;
            if (request.Deadline.Kind == DateTimeKind.Utc)
            {
                deadlineUtc = request.Deadline;
            }
            else
            {
                // Treat DateTimeKind.Unspecified as Bangladesh local time
                var bangladeshTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Bangladesh Standard Time");
                var localDeadline = DateTime.SpecifyKind(request.Deadline, DateTimeKind.Unspecified);
                deadlineUtc = TimeZoneInfo.ConvertTimeToUtc(localDeadline, bangladeshTimeZone);
            }

            assignment.Title = request.Title;
            assignment.Description = request.Description;
            assignment.Deadline = deadlineUtc;
            assignment.MaxMarks = request.MaxMarks;
            assignment.Status = request.Status;
            assignment.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return assignment;
        }

        public async Task<bool> DeleteAssignmentAsync(Guid id, Guid teacherId)
        {
            var assignment = await GetAssignmentByIdAsync(id);
            if (assignment == null)
            {
                return false;
            }

            if (assignment.CreatedById != teacherId)
            {
                throw new UnauthorizedAccessException("You can only delete your own assignments.");
            }

            var hasSubmissions = await _dbContext.Submissions.AnyAsync(s => s.AssignmentId == id);
            if (hasSubmissions)
            {
                throw new InvalidOperationException("Cannot delete assignment with existing submissions.");
            }

            _dbContext.Assignments.Remove(assignment);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PublishAssignmentAsync(Guid id, Guid teacherId)
        {
            var assignment = await GetAssignmentByIdAsync(id);
            if (assignment == null)
            {
                return false;
            }

            if (assignment.CreatedById != teacherId)
            {
                throw new UnauthorizedAccessException("You can only publish your own assignments.");
            }

            if (assignment.Status == AssignmentStatus.Published)
            {
                return true; // Already published
            }

            if (string.IsNullOrWhiteSpace(assignment.Title))
            {
                throw new InvalidOperationException("Assignment must have a title before publishing.");
            }

            var isAssigned = await _dbContext.TeacherAssignments
                .AnyAsync(ta => ta.TeacherId == teacherId 
                              && ta.SubjectId == assignment.SubjectId 
                              && ta.ClassroomId == assignment.ClassroomId 
                              && ta.IsActive);

            if (!isAssigned)
            {
                throw new InvalidOperationException("You are no longer assigned to teach this course for this batch.");
            }

            assignment.Status = AssignmentStatus.Published;
            assignment.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<object> GetTeacherAssignmentsAsync(Guid teacherId)
        {
            var assignments = await _dbContext.Assignments
                .Include(a => a.Subject)
                .Include(a => a.Classroom)
                .Where(a => a.CreatedById == teacherId)
                .Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.Description,
                    a.Deadline,
                    a.MaxMarks,
                    Status = a.Status.ToString(),
                    a.SubjectId,
                    SubjectName = a.Subject.Name,
                    SubjectCode = a.Subject.Code,
                    a.ClassroomId,
                    ClassroomName = a.Classroom.Name,
                    a.CreatedAt,
                    a.UpdatedAt
                })
                .ToListAsync();

            return assignments;
        }

        public async Task<object> GetAssignmentSubmissionsAsync(Guid assignmentId, Guid teacherId)
        {
            var assignment = await GetAssignmentByIdAsync(assignmentId);
            if (assignment == null)
            {
                return null;
            }

            if (assignment.CreatedById != teacherId)
            {
                throw new UnauthorizedAccessException("You can only view submissions for your own assignments.");
            }

            var submissions = await _dbContext.Submissions
                .Where(s => s.AssignmentId == assignmentId)
                .Select(s => new
                {
                    s.Id,
                    s.StudentId,
                    StudentName = s.Student.FullName,
                    StudentEmail = s.Student.Email,
                    s.SubmittedAt,
                    Status = s.Status.ToString(),
                    s.Marks,
                    s.Feedback
                })
                .ToListAsync();

            return new
            {
                AssignmentId = assignment.Id,
                AssignmentTitle = assignment.Title,
                Submissions = submissions
            };
        }
    }
}
