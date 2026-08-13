using AssignmentApi.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AssignmentApi.Services
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateSubmissionPdf(Submission submission)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(column =>
                        {
                            column.Item().Text("ASSIGNMENT SUBMISSION").Bold().FontSize(20).FontColor(Colors.Blue.Darken2);
                            column.Item().Text($"Generated on {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss UTC}").FontSize(10).FontColor(Colors.Grey.Darken1);
                        });
                    });

                    page.Content().Column(column =>
                    {
                        // Assignment Information
                        column.Item().PaddingBottom(10).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                        column.Item().Text("Assignment Information").Bold().FontSize(14);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(100);
                                columns.RelativeColumn();
                            });

                            table.Cell().Text("Title:").Bold();
                            table.Cell().Text(submission.Assignment?.Title ?? "N/A");

                            table.Cell().Text("Subject:").Bold();
                            table.Cell().Text(submission.Assignment?.Subject?.Name ?? "N/A");

                            table.Cell().Text("Batch/Classroom:").Bold();
                            table.Cell().Text(submission.Assignment?.Classroom?.Name ?? "N/A");

                            table.Cell().Text("Student:").Bold();
                            table.Cell().Text(submission.Student?.FullName ?? "N/A");

                            table.Cell().Text("Email:").Bold();
                            table.Cell().Text(submission.Student?.Email ?? "N/A");
                        });

                        column.Item().PaddingTop(15);

                        // Submission Information
                        column.Item().PaddingBottom(10).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                        column.Item().Text("Submission Information").Bold().FontSize(14);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(100);
                                columns.RelativeColumn();
                            });

                            table.Cell().Text("Submitted At:").Bold();
                            table.Cell().Text(submission.SubmittedAt.ToString("yyyy-MM-dd HH:mm:ss"));

                            table.Cell().Text("Deadline:").Bold();
                            table.Cell().Text(submission.Assignment?.Deadline.ToString("yyyy-MM-dd HH:mm:ss") ?? "N/A");

                            table.Cell().Text("Status:").Bold();
                            table.Cell().Text(submission.Status.ToString());
                        });

                        column.Item().PaddingTop(15);

                        // Answer Section
                        column.Item().PaddingBottom(10).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                        column.Item().Text("Answer").Bold().FontSize(14);

                        column.Item().PaddingTop(10);
                        column.Item().Text(submission.Content ?? "No content provided").FontSize(11);

                        column.Item().PaddingTop(15);

                        // Evaluation Section
                        column.Item().PaddingBottom(10).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                        column.Item().Text("Evaluation").Bold().FontSize(14);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(100);
                                columns.RelativeColumn();
                            });

                            table.Cell().Text("Marks:").Bold();
                            table.Cell().Text($"{submission.Marks?.ToString() ?? "Not graded"} / {submission.Assignment?.MaxMarks.ToString() ?? "N/A"}");

                            table.Cell().Text("Teacher Feedback:").Bold();
                            table.Cell().Text(submission.Feedback ?? "No feedback provided");

                            table.Cell().Text("Teacher:").Bold();
                            table.Cell().Text(submission.Assignment?.CreatedBy?.FullName ?? "N/A");
                        });
                    });

                    page.Footer().AlignCenter().Text("Assignment Management System - Submission Report").FontSize(9).FontColor(Colors.Grey.Darken1);
                });
            }).GeneratePdf();
        }
    }
}