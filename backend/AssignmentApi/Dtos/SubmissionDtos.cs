using System;
using System.ComponentModel.DataAnnotations;
using AssignmentApi.Models;

namespace AssignmentApi.Dtos
{
    public class SubmissionCreateRequest
    {
        [Required]
        public Guid AssignmentId { get; set; }

        public string Content { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string? OriginalFileName { get; set; }

        public string? StoredFileName { get; set; }

        public string? ContentType { get; set; }

        public long? FileSize { get; set; }
    }

    public class SubmissionUpdateRequest
    {
        public string Content { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string? OriginalFileName { get; set; }

        public string? StoredFileName { get; set; }

        public string? ContentType { get; set; }

        public long? FileSize { get; set; }
    }

    public class SubmissionReviewRequest
    {
        public int Marks { get; set; }
        public string Feedback { get; set; } = string.Empty;
        public SubmissionStatus Status { get; set; } = SubmissionStatus.Graded;
    }

    public class SubmissionResponse
    {
        public Guid Id { get; set; }
        public Guid AssignmentId { get; set; }
        public string AssignmentTitle { get; set; } = null!;
        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = null!;
        public string Content { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string? OriginalFileName { get; set; }
        public string? StoredFileName { get; set; }
        public string? ContentType { get; set; }
        public long? FileSize { get; set; }
        public DateTime SubmittedAt { get; set; }
        public int? Marks { get; set; }
        public string Feedback { get; set; } = string.Empty;
        public SubmissionStatus Status { get; set; }
    }
}
