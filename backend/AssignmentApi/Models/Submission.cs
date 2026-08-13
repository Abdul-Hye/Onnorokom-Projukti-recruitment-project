using System;
using System.ComponentModel.DataAnnotations;

namespace AssignmentApi.Models
{
    public enum SubmissionStatus
    {
        Submitted,
        UnderReview,
        Reviewed,
        Graded,
        Late
    }

    public class Submission
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid AssignmentId { get; set; }
        public Assignment Assignment { get; set; } = null!;

        [Required]
        public Guid StudentId { get; set; }
        public User Student { get; set; } = null!;

        [Required]
        public string Content { get; set; } = null!;

        public string? FilePath { get; set; }

        public string? OriginalFileName { get; set; }

        public string? StoredFileName { get; set; }

        public string? ContentType { get; set; }

        public long? FileSize { get; set; }

        [Required]
        public DateTime SubmittedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? Marks { get; set; }

        public string? Feedback { get; set; }

        [Required]
        public SubmissionStatus Status { get; set; }
    }
}
