using System;
using System.ComponentModel.DataAnnotations;
using AssignmentApi.Models;

namespace AssignmentApi.Dtos
{
    public class AssignmentCreateRequest
    {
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

        [Required]
        public Guid ClassroomId { get; set; }
    }

    public class AssignmentUpdateRequest
    {
        [Required]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        public int MaxMarks { get; set; }

        [Required]
        public AssignmentStatus Status { get; set; }
    }

    public class AssignmentResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime Deadline { get; set; }
        public int MaxMarks { get; set; }
        public string Status { get; set; } = null!;
        public Guid SubjectId { get; set; }
        public string SubjectName { get; set; } = null!;
        public Guid ClassroomId { get; set; }
        public string ClassroomName { get; set; } = null!;
        public Guid CreatedById { get; set; }
        public string CreatedByName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsDeadlinePassed { get; set; }
    }
}
