using System;
using System.ComponentModel.DataAnnotations;

namespace AssignmentApi.Dtos
{
    public class ClassroomCreateRequest
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }

    public class ClassroomUpdateRequest
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }

    public class SubjectCreateRequest
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Code { get; set; }

        public string? Description { get; set; }
    }

    public class SubjectUpdateRequest
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Code { get; set; }

        public string? Description { get; set; }
    }

    public class EnrollmentCreateRequest
    {
        [Required]
        public Guid StudentId { get; set; }

        [Required]
        public Guid ClassroomId { get; set; }
    }

    public class TeacherAssignmentCreateRequest
    {
        [Required]
        public Guid TeacherId { get; set; }

        [Required]
        public Guid SubjectId { get; set; }

        [Required]
        public Guid ClassroomId { get; set; }
    }
}
