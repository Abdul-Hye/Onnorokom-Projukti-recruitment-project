using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Dtos;
using AssignmentApi.Models;
using AssignmentApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Http;

namespace AssignmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubmissionsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IPdfService _pdfService;
        private readonly IFileStorageService _fileStorageService;

        public SubmissionsController(ApplicationDbContext dbContext, IPdfService pdfService, IFileStorageService fileStorageService)
        {
            _dbContext = dbContext;
            _pdfService = pdfService;
            _fileStorageService = fileStorageService;
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> CreateSubmission([FromBody] SubmissionCreateRequest request)
        {
            var studentIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(studentIdStr)) return Unauthorized();
            var studentId = Guid.Parse(studentIdStr);
            
            var assignment = await _dbContext.Assignments
                .Include(a => a.Classroom)
                .Include(a => a.Subject)
                .FirstOrDefaultAsync(a => a.Id == request.AssignmentId);
            
            if (assignment == null)
            {
                return BadRequest(new { message = "Assignment not found." });
            }

            // Check if assignment is published (draft assignments cannot be submitted)
            if (assignment.Status != AssignmentStatus.Published)
            {
                return BadRequest(new { message = "Assignment is not published yet." });
            }

            // Check if classroom or subject is inactive
            if (!assignment.Classroom.IsActive)
            {
                return Conflict(new { message = "Cannot submit to an inactive classroom." });
            }

            if (!assignment.Subject.IsActive)
            {
                return Conflict(new { message = "Cannot submit to an inactive course." });
            }

            // Check deadline enforcement
            if (assignment.Deadline <= DateTime.UtcNow)
            {
                return Conflict(new { message = "Assignment submission deadline has passed." });
            }

            // Verify student is enrolled in the assignment's classroom
            var isEnrolled = await _dbContext.Enrollments
                .AnyAsync(e => e.StudentId == studentId && e.ClassroomId == assignment.ClassroomId && e.IsActive);
            
            if (!isEnrolled)
            {
                return Forbid();
            }

            var existing = await _dbContext.Submissions.FirstOrDefaultAsync(s => s.AssignmentId == request.AssignmentId && s.StudentId == studentId);
            if (existing != null)
            {
                if (existing.Marks != null)
                {
                    return Conflict(new { message = "Submission cannot be modified after teacher grading." });
                }
                return BadRequest(new { message = "A submission already exists for this assignment." });
            }

            var submission = new Submission
            {
                Id = Guid.NewGuid(),
                AssignmentId = request.AssignmentId,
                StudentId = studentId,
                Content = request.Content,
                FilePath = request.FilePath,
                OriginalFileName = request.OriginalFileName,
                StoredFileName = request.StoredFileName,
                ContentType = request.ContentType,
                FileSize = request.FileSize,
                SubmittedAt = DateTime.UtcNow,
                Status = SubmissionStatus.Submitted
            };

            _dbContext.Submissions.Add(submission);
            await _dbContext.SaveChangesAsync();

            // Reload submission with related data for response
            var submissionWithRelations = await _dbContext.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.Id == submission.Id);

            var response = new SubmissionResponse
            {
                Id = submissionWithRelations.Id,
                AssignmentId = submissionWithRelations.AssignmentId,
                AssignmentTitle = submissionWithRelations.Assignment.Title,
                StudentId = submissionWithRelations.StudentId,
                StudentName = submissionWithRelations.Student.FullName,
                Content = submissionWithRelations.Content,
                FilePath = submissionWithRelations.FilePath,
                OriginalFileName = submissionWithRelations.OriginalFileName,
                StoredFileName = submissionWithRelations.StoredFileName,
                ContentType = submissionWithRelations.ContentType,
                FileSize = submissionWithRelations.FileSize,
                SubmittedAt = submissionWithRelations.SubmittedAt,
                Marks = submissionWithRelations.Marks,
                Feedback = submissionWithRelations.Feedback,
                Status = submissionWithRelations.Status
            };

            return CreatedAtAction(nameof(GetSubmissionById), new { id = submission.Id }, response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> UpdateSubmission(Guid id, [FromBody] SubmissionUpdateRequest request)
        {
            var studentIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(studentIdStr)) return Unauthorized();
            var studentId = Guid.Parse(studentIdStr);
            var submission = await _dbContext.Submissions
                .Include(s => s.Assignment)
                .ThenInclude(a => a.Classroom)
                .Include(s => s.Assignment)
                .ThenInclude(a => a.Subject)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (submission == null || submission.StudentId != studentId)
            {
                return NotFound();
            }

            // Check if submission is already graded
            if (submission.Marks != null)
            {
                return Conflict(new { message = "Submission cannot be modified after teacher grading." });
            }

            // Check if classroom or subject is inactive
            if (!submission.Assignment.Classroom.IsActive)
            {
                return Conflict(new { message = "Cannot modify submission for an inactive classroom." });
            }

            if (!submission.Assignment.Subject.IsActive)
            {
                return Conflict(new { message = "Cannot modify submission for an inactive course." });
            }

            // Check if deadline has passed
            if (submission.Assignment.Deadline <= DateTime.UtcNow)
            {
                return Conflict(new { message = "Submission cannot be modified after the assignment deadline." });
            }

            submission.Content = request.Content;
            submission.FilePath = request.FilePath;
            submission.OriginalFileName = request.OriginalFileName;
            submission.StoredFileName = request.StoredFileName;
            submission.ContentType = request.ContentType;
            submission.FileSize = request.FileSize;
            submission.SubmittedAt = DateTime.UtcNow;
            submission.Status = SubmissionStatus.Submitted;
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("upload")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> UploadSubmissionFile([FromForm] IFormFile file, [FromForm] Guid assignmentId)
        {
            var studentIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(studentIdStr)) return Unauthorized();
            var studentId = Guid.Parse(studentIdStr);

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "No file uploaded." });
            }

            // Validate file size
            if (!_fileStorageService.IsFileSizeValid(file.Length))
            {
                return BadRequest(new { message = "File size cannot exceed 10 MB." });
            }

            // Validate file type
            if (!_fileStorageService.IsAllowedFileType(file.FileName))
            {
                return BadRequest(new { message = "Only PDF and DOCX files are allowed." });
            }

            // Validate content type
            var contentType = file.ContentType;
            if (string.IsNullOrEmpty(contentType))
            {
                contentType = _fileStorageService.GetContentType(file.FileName);
            }

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            var fileData = memoryStream.ToArray();

            // Store file
            var storedFileName = await _fileStorageService.StoreFileAsync(file.FileName, fileData, contentType);

            // Return file metadata for the frontend to include in submission
            return Ok(new
            {
                originalFileName = file.FileName,
                storedFileName = storedFileName,
                contentType = contentType,
                fileSize = file.Length
            });
        }

        [HttpGet("{id}/file")]
        [Authorize]
        public async Task<IActionResult> DownloadSubmissionFile(Guid id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
            var userId = Guid.Parse(userIdStr);
            var userRole = User.FindFirstValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");

            var submission = await _dbContext.Submissions
                .Include(s => s.Student)
                .Include(s => s.Assignment)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (submission == null)
            {
                return NotFound(new { message = "Submission not found." });
            }

            // Authorization check
            if (userRole == "Student")
            {
                // Students can only download their own files
                if (submission.StudentId != userId)
                {
                    return Forbid();
                }
            }
            else if (userRole == "Teacher")
            {
                // Teachers can only download files from their own assignments
                var teacherAssignment = await _dbContext.TeacherAssignments
                    .AnyAsync(ta => ta.TeacherId == userId && 
                                  ta.SubjectId == submission.Assignment.SubjectId && 
                                  ta.ClassroomId == submission.Assignment.ClassroomId);
                if (!teacherAssignment)
                {
                    return Forbid();
                }
            }
            // Admin can download any file

            if (string.IsNullOrEmpty(submission.StoredFileName))
            {
                return NotFound(new { message = "No file attached to this submission." });
            }

            try
            {
                var fileData = await _fileStorageService.GetFileAsync(submission.StoredFileName);
                var contentType = submission.ContentType ?? _fileStorageService.GetContentType(submission.StoredFileName ?? "file");
                var downloadFileName = submission.OriginalFileName ?? $"submission_{id}";

                return File(fileData, contentType, downloadFileName);
            }
            catch (FileNotFoundException)
            {
                return NotFound(new { message = "File not found on server." });
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetSubmissionById(Guid id)
        {
            var submission = await _dbContext.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (submission == null)
            {
                return NotFound();
            }

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
            var userId = Guid.Parse(userIdStr);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role == Role.Student.ToString() && submission.StudentId != userId)
            {
                return Forbid();
            }

            return Ok(new SubmissionResponse
            {
                Id = submission.Id,
                AssignmentId = submission.AssignmentId,
                AssignmentTitle = submission.Assignment.Title,
                StudentId = submission.StudentId,
                StudentName = submission.Student.FullName,
                Content = submission.Content,
                FilePath = submission.FilePath,
                OriginalFileName = submission.OriginalFileName,
                StoredFileName = submission.StoredFileName,
                ContentType = submission.ContentType,
                FileSize = submission.FileSize,
                SubmittedAt = submission.SubmittedAt,
                Marks = submission.Marks,
                Feedback = submission.Feedback,
                Status = submission.Status
            });
        }

        [HttpGet("student/me")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMySubmissions()
        {
            var studentIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(studentIdStr)) return Unauthorized();
            var studentId = Guid.Parse(studentIdStr);
            var submissions = await _dbContext.Submissions
                .Include(s => s.Assignment)
                .Where(s => s.StudentId == studentId)
                .Select(s => new SubmissionResponse
                {
                    Id = s.Id,
                    AssignmentId = s.AssignmentId,
                    AssignmentTitle = s.Assignment.Title,
                    StudentId = s.StudentId,
                    StudentName = s.Student.FullName,
                    Content = s.Content,
                    FilePath = s.FilePath,
                    OriginalFileName = s.OriginalFileName,
                    StoredFileName = s.StoredFileName,
                    ContentType = s.ContentType,
                    FileSize = s.FileSize,
                    SubmittedAt = s.SubmittedAt,
                    Marks = s.Marks,
                    Feedback = s.Feedback,
                    Status = s.Status
                }).ToListAsync();

            return Ok(submissions);
        }

        [HttpGet("assignment/{assignmentId}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetSubmissionsForAssignment(Guid assignmentId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
            var userId = Guid.Parse(userIdStr);
            var role = User.FindFirstValue(ClaimTypes.Role);

            var assignment = await _dbContext.Assignments.FindAsync(assignmentId);
            if (assignment == null)
            {
                return NotFound();
            }

            if (role == Role.Teacher.ToString() && assignment.CreatedById != userId)
            {
                return Forbid();
            }

            var submissions = await _dbContext.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .Where(s => s.AssignmentId == assignmentId)
                .Select(s => new SubmissionResponse
                {
                    Id = s.Id,
                    AssignmentId = s.AssignmentId,
                    AssignmentTitle = s.Assignment.Title,
                    StudentId = s.StudentId,
                    StudentName = s.Student.FullName,
                    Content = s.Content,
                    FilePath = s.FilePath,
                    OriginalFileName = s.OriginalFileName,
                    StoredFileName = s.StoredFileName,
                    ContentType = s.ContentType,
                    FileSize = s.FileSize,
                    SubmittedAt = s.SubmittedAt,
                    Marks = s.Marks,
                    Feedback = s.Feedback,
                    Status = s.Status
                }).ToListAsync();

            return Ok(submissions);
        }

        [HttpPost("{id}/review")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> ReviewSubmission(Guid id, [FromBody] SubmissionReviewRequest request)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
            var userId = Guid.Parse(userIdStr);

            var submission = await _dbContext.Submissions.Include(s => s.Assignment).FirstOrDefaultAsync(s => s.Id == id);
            if (submission == null)
            {
                return NotFound();
            }

            if (submission.Assignment.CreatedById != userId)
            {
                return Forbid();
            }

            // Validate marks against assignment's maximum marks
            if (request.Marks < 0)
            {
                return BadRequest(new { message = "Marks cannot be negative." });
            }

            if (request.Marks > submission.Assignment.MaxMarks)
            {
                return BadRequest(new { message = $"Marks must be between 0 and the maximum marks ({submission.Assignment.MaxMarks})." });
            }

            submission.Marks = request.Marks;
            submission.Feedback = request.Feedback;
            submission.Status = request.Status;

            await _dbContext.SaveChangesAsync();

            // Reload submission with related data for response
            var submissionWithRelations = await _dbContext.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.Id == id);

            var response = new SubmissionResponse
            {
                Id = submissionWithRelations.Id,
                AssignmentId = submissionWithRelations.AssignmentId,
                AssignmentTitle = submissionWithRelations.Assignment.Title,
                StudentId = submissionWithRelations.StudentId,
                StudentName = submissionWithRelations.Student.FullName,
                Content = submissionWithRelations.Content,
                FilePath = submissionWithRelations.FilePath,
                OriginalFileName = submissionWithRelations.OriginalFileName,
                StoredFileName = submissionWithRelations.StoredFileName,
                ContentType = submissionWithRelations.ContentType,
                FileSize = submissionWithRelations.FileSize,
                SubmittedAt = submissionWithRelations.SubmittedAt,
                Marks = submissionWithRelations.Marks,
                Feedback = submissionWithRelations.Feedback,
                Status = submissionWithRelations.Status
            };

            return Ok(response);
        }

        [HttpGet("{id}/pdf")]
        [Authorize]
        public async Task<IActionResult> DownloadSubmissionPdf(Guid id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
            var userId = Guid.Parse(userIdStr);
            var role = User.FindFirstValue(ClaimTypes.Role);

            var submission = await _dbContext.Submissions
                .Include(s => s.Assignment)
                    .ThenInclude(a => a.Subject)
                .Include(s => s.Assignment)
                    .ThenInclude(a => a.Classroom)
                .Include(s => s.Assignment)
                    .ThenInclude(a => a.CreatedBy)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (submission == null)
            {
                return NotFound(new { message = "Submission not found." });
            }

            // Authorization checks
            if (role == Role.Student.ToString())
            {
                // Students can only download their own submissions
                if (submission.StudentId != userId)
                {
                    return Forbid();
                }
            }
            else if (role == Role.Teacher.ToString())
            {
                // Teachers can only download submissions from their own assignments
                if (submission.Assignment.CreatedById != userId)
                {
                    return Forbid();
                }
            }
            // Admins can download any submission (no restriction)

            try
            {
                var pdfBytes = _pdfService.GenerateSubmissionPdf(submission);
                
                // Generate meaningful filename
                var subjectName = submission.Assignment?.Subject?.Name ?? "Subject";
                var studentName = submission.Student?.FullName ?? "Student";
                var safeFileName = $"{subjectName}_{studentName}_{id}.pdf";
                // Remove invalid characters from filename
                var invalidChars = new char[] { '<', '>', ':', '"', '/', '\\', '|', '?', '*' };
                safeFileName = string.Join("_", safeFileName.Split(invalidChars));

                return File(pdfBytes, "application/pdf", safeFileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Unable to generate PDF: {ex.Message}" });
            }
        }
    }
}
