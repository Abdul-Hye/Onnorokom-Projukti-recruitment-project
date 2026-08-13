using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AssignmentApi.Models
{
    public class Assignment
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        public int MaxMarks { get; set; }

        [Required]
        public AssignmentStatus Status { get; set; }

        [Required]
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;

        [Required]
        public Guid ClassroomId { get; set; }
        public Classroom Classroom { get; set; } = null!;

        [Required]
        public Guid CreatedById { get; set; }
        public User CreatedBy { get; set; } = null!;

        [Required]
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
    }
}
