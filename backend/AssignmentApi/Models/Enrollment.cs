using System;
using System.ComponentModel.DataAnnotations;

namespace AssignmentApi.Models
{
    public class Enrollment
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid StudentId { get; set; }
        public User Student { get; set; } = null!;

        [Required]
        public Guid ClassroomId { get; set; }
        public Classroom Classroom { get; set; } = null!;

        [Required]
        public DateTime EnrolledAt { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;
    }
}
