using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Models;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Services
{
    public class ExcelReportService : IExcelReportService
    {
        private readonly ApplicationDbContext _dbContext;

        public ExcelReportService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public ApplicationDbContext DbContext => _dbContext;

        public async Task<byte[]> GenerateClassroomReportAsync(Guid classroomId, Guid? requestingTeacherId = null)
        {
            // Verify authorization if teacher is requesting
            if (requestingTeacherId.HasValue)
            {
                var isAuthorized = await _dbContext.TeacherAssignments
                    .AnyAsync(ta => ta.TeacherId == requestingTeacherId.Value && 
                                  ta.ClassroomId == classroomId && 
                                  ta.IsActive);
                if (!isAuthorized)
                {
                    throw new UnauthorizedAccessException("You are not authorized to generate reports for this classroom.");
                }
            }

            var classroom = await _dbContext.Classrooms.FindAsync(classroomId);
            if (classroom == null)
            {
                throw new InvalidOperationException("Classroom not found.");
            }

            // Get all enrolled students
            var enrolledStudents = await _dbContext.Enrollments
                .Where(e => e.ClassroomId == classroomId && e.IsActive)
                .Include(e => e.Student)
                .ToListAsync();

            // Get all assignments for this classroom
            var assignments = await _dbContext.Assignments
                .Where(a => a.ClassroomId == classroomId)
                .Include(a => a.Subject)
                .Include(a => a.CreatedBy)
                .ToListAsync();

            // Get all submissions for this classroom
            var assignmentIds = assignments.Select(a => a.Id).ToList();
            var submissions = await _dbContext.Submissions
                .Where(s => assignmentIds.Contains(s.AssignmentId))
                .Include(s => s.Student)
                .Include(s => s.Assignment)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Student Results");

            // Add headers
            worksheet.Cell("B1").Value = $"Classroom Report - {classroom.Name}";
            worksheet.Cell("B1").Style.Font.Bold = true;
            worksheet.Cell("B1").Style.Font.FontSize = 16;
            worksheet.Range("B1:G1").Merge();

            worksheet.Cell("B2").Value = $"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}";
            worksheet.Range("B2:G2").Merge();

            worksheet.Cell("B4").Value = "Summary";
            worksheet.Cell("B4").Style.Font.Bold = true;

            worksheet.Cell("B5").Value = $"Total Students: {enrolledStudents.Count}";
            worksheet.Cell("B6").Value = $"Total Assignments: {assignments.Count}";
            worksheet.Cell("B7").Value = $"Total Submissions: {submissions.Count}";

            // Calculate statistics
            var gradedSubmissions = submissions.Where(s => s.Marks.HasValue).ToList();
            if (gradedSubmissions.Any())
            {
                var averageMarks = gradedSubmissions.Average(s => s.Marks.Value);
                var highestMarks = gradedSubmissions.Max(s => s.Marks.Value);
                var lowestMarks = gradedSubmissions.Min(s => s.Marks.Value);

                worksheet.Cell("B8").Value = $"Average Marks: {averageMarks:F2}";
                worksheet.Cell("B9").Value = $"Highest Marks: {highestMarks}";
                worksheet.Cell("B10").Value = $"Lowest Marks: {lowestMarks}";
            }

            // Add data headers
            var headers = new[] { "Student ID", "Student Name", "Student Email", "Assignment ID", "Assignment Title", "Course/Subject", "Submitted At", "Status", "Marks", "Max Marks", "Percentage", "Teacher", "Feedback" };
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(12, i + 2).Value = headers[i];
                worksheet.Cell(12, i + 2).Style.Font.Bold = true;
                worksheet.Cell(12, i + 2).Style.Fill.BackgroundColor = XLColor.LightGray;
            }

            int row = 13;
            foreach (var student in enrolledStudents)
            {
                foreach (var assignment in assignments)
                {
                    var submission = submissions.FirstOrDefault(s => s.StudentId == student.StudentId && s.AssignmentId == assignment.Id);

                    worksheet.Cell(row, 2).Value = student.Student.NumericId;
                    worksheet.Cell(row, 3).Value = student.Student.FullName;
                    worksheet.Cell(row, 4).Value = student.Student.Email;
                    worksheet.Cell(row, 5).Value = assignment.Id.ToString();
                    worksheet.Cell(row, 6).Value = assignment.Title;
                    worksheet.Cell(row, 7).Value = assignment.Subject.Name;
                    
                    if (submission != null)
                    {
                        worksheet.Cell(row, 8).Value = submission.SubmittedAt.ToString("yyyy-MM-dd HH:mm");
                        worksheet.Cell(row, 9).Value = submission.Status.ToString();
                        
                        if (submission.Marks.HasValue)
                        {
                            worksheet.Cell(row, 10).Value = submission.Marks.Value;
                            worksheet.Cell(row, 11).Value = assignment.MaxMarks;
                            
                            if (assignment.MaxMarks > 0)
                            {
                                var percentage = (submission.Marks.Value * 100.0) / assignment.MaxMarks;
                                worksheet.Cell(row, 12).Value = percentage;
                                worksheet.Cell(row, 12).Style.NumberFormat.Format = "0.00";
                            }
                        }
                        else
                        {
                            worksheet.Cell(row, 10).Value = "Pending";
                            worksheet.Cell(row, 11).Value = assignment.MaxMarks;
                            worksheet.Cell(row, 12).Value = "-";
                        }
                        
                        worksheet.Cell(row, 13).Value = assignment.CreatedBy.FullName;
                        worksheet.Cell(row, 14).Value = submission.Feedback ?? "No feedback";
                    }
                    else
                    {
                        worksheet.Cell(row, 8).Value = "-";
                        worksheet.Cell(row, 9).Value = "Not Submitted";
                        worksheet.Cell(row, 10).Value = "-";
                        worksheet.Cell(row, 11).Value = assignment.MaxMarks;
                        worksheet.Cell(row, 12).Value = "-";
                        worksheet.Cell(row, 13).Value = assignment.CreatedBy.FullName;
                        worksheet.Cell(row, 14).Value = "-";
                    }

                    row++;
                }
            }

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            // Freeze header row
            worksheet.SheetView.FreezeRows(12);

            // Add auto filter
            worksheet.Range(12, 2, row - 1, 14).SetAutoFilter();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public async Task<byte[]> GenerateAssignmentReportAsync(Guid assignmentId, Guid? requestingTeacherId = null)
        {
            var assignment = await _dbContext.Assignments
                .Include(a => a.Subject)
                .Include(a => a.Classroom)
                .Include(a => a.CreatedBy)
                .FirstOrDefaultAsync(a => a.Id == assignmentId);

            if (assignment == null)
            {
                throw new InvalidOperationException("Assignment not found.");
            }

            // Verify authorization if teacher is requesting
            if (requestingTeacherId.HasValue)
            {
                var isAuthorized = await _dbContext.TeacherAssignments
                    .AnyAsync(ta => ta.TeacherId == requestingTeacherId.Value && 
                                  ta.SubjectId == assignment.SubjectId && 
                                  ta.ClassroomId == assignment.ClassroomId && 
                                  ta.IsActive);
                if (!isAuthorized)
                {
                    throw new UnauthorizedAccessException("You are not authorized to generate reports for this assignment.");
                }
            }

            // Get all enrolled students in the classroom
            var enrolledStudents = await _dbContext.Enrollments
                .Where(e => e.ClassroomId == assignment.ClassroomId && e.IsActive)
                .Include(e => e.Student)
                .ToListAsync();

            // Get all submissions for this assignment
            var submissions = await _dbContext.Submissions
                .Where(s => s.AssignmentId == assignmentId)
                .Include(s => s.Student)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Student Results");

            // Add headers
            worksheet.Cell("B1").Value = $"Assignment Report - {assignment.Title}";
            worksheet.Cell("B1").Style.Font.Bold = true;
            worksheet.Cell("B1").Style.Font.FontSize = 16;
            worksheet.Range("B1:G1").Merge();

            worksheet.Cell("B2").Value = $"Course: {assignment.Subject.Name}";
            worksheet.Range("B2:G2").Merge();

            worksheet.Cell("B3").Value = $"Classroom: {assignment.Classroom.Name}";
            worksheet.Range("B3:G3").Merge();

            worksheet.Cell("B4").Value = $"Teacher: {assignment.CreatedBy.FullName}";
            worksheet.Range("B4:G4").Merge();

            worksheet.Cell("B5").Value = $"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}";
            worksheet.Range("B5:G5").Merge();

            worksheet.Cell("B7").Value = "Summary";
            worksheet.Cell("B7").Style.Font.Bold = true;

            worksheet.Cell("B8").Value = $"Total Students: {enrolledStudents.Count}";
            worksheet.Cell("B9").Value = $"Submitted: {submissions.Count}";
            worksheet.Cell("B10").Value = $"Not Submitted: {enrolledStudents.Count - submissions.Count}";

            var gradedSubmissions = submissions.Where(s => s.Marks.HasValue).ToList();
            worksheet.Cell("B11").Value = $"Graded: {gradedSubmissions.Count}";

            if (gradedSubmissions.Any())
            {
                var averageMarks = gradedSubmissions.Average(s => s.Marks.Value);
                var highestMarks = gradedSubmissions.Max(s => s.Marks.Value);
                var lowestMarks = gradedSubmissions.Min(s => s.Marks.Value);
                var averagePercentage = gradedSubmissions.Average(s => (s.Marks.Value * 100.0) / assignment.MaxMarks);

                worksheet.Cell("B12").Value = $"Average Marks: {averageMarks:F2}";
                worksheet.Cell("B13").Value = $"Highest Marks: {highestMarks}";
                worksheet.Cell("B14").Value = $"Lowest Marks: {lowestMarks}";
                worksheet.Cell("B15").Value = $"Average Percentage: {averagePercentage:F2}%";
            }

            // Add data headers
            var headers = new[] { "Student ID", "Student Name", "Student Email", "Submission Status", "Submitted At", "Marks", "Max Marks", "Percentage", "Feedback", "Graded At" };
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(17, i + 2).Value = headers[i];
                worksheet.Cell(17, i + 2).Style.Font.Bold = true;
                worksheet.Cell(17, i + 2).Style.Fill.BackgroundColor = XLColor.LightGray;
            }

            int row = 18;
            foreach (var student in enrolledStudents)
            {
                var submission = submissions.FirstOrDefault(s => s.StudentId == student.StudentId);

                worksheet.Cell(row, 2).Value = student.Student.NumericId;
                worksheet.Cell(row, 3).Value = student.Student.FullName;
                worksheet.Cell(row, 4).Value = student.Student.Email;

                if (submission != null)
                {
                    worksheet.Cell(row, 5).Value = submission.Status.ToString();
                    worksheet.Cell(row, 6).Value = submission.SubmittedAt.ToString("yyyy-MM-dd HH:mm");
                    
                    if (submission.Marks.HasValue)
                    {
                        worksheet.Cell(row, 7).Value = submission.Marks.Value;
                        worksheet.Cell(row, 8).Value = assignment.MaxMarks;
                        
                        if (assignment.MaxMarks > 0)
                        {
                            var percentage = (submission.Marks.Value * 100.0) / assignment.MaxMarks;
                            worksheet.Cell(row, 9).Value = percentage;
                            worksheet.Cell(row, 9).Style.NumberFormat.Format = "0.00";
                        }
                    }
                    else
                    {
                        worksheet.Cell(row, 7).Value = "Pending";
                        worksheet.Cell(row, 8).Value = assignment.MaxMarks;
                        worksheet.Cell(row, 9).Value = "-";
                    }
                    
                    worksheet.Cell(row, 10).Value = submission.Feedback ?? "No feedback";
                    worksheet.Cell(row, 11).Value = submission.UpdatedAt?.ToString("yyyy-MM-dd HH:mm") ?? "-";
                }
                else
                {
                    worksheet.Cell(row, 5).Value = "Not Submitted";
                    worksheet.Cell(row, 6).Value = "-";
                    worksheet.Cell(row, 7).Value = "-";
                    worksheet.Cell(row, 8).Value = assignment.MaxMarks;
                    worksheet.Cell(row, 9).Value = "-";
                    worksheet.Cell(row, 10).Value = "-";
                    worksheet.Cell(row, 11).Value = "-";
                }

                row++;
            }

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            // Freeze header row
            worksheet.SheetView.FreezeRows(17);

            // Add auto filter
            worksheet.Range(17, 2, row - 1, 11).SetAutoFilter();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
