using System;
using System.ComponentModel.DataAnnotations;

namespace AssignmentApi.Models
{
    public class TeacherAssignment
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid TeacherId { get; set; }
        public User Teacher { get; set; } = null!;

        [Required]
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;

        [Required]
        public Guid ClassroomId { get; set; }
        public Classroom Classroom { get; set; } = null!;

        [Required]
        public DateTime AssignedAt { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;
    }
}
