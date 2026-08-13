using System;
using System.ComponentModel.DataAnnotations;
using AssignmentApi.Models;

namespace AssignmentApi.Dtos
{
    public class UserUpdateRequest
    {
        [Required]
        public string FullName { get; set; } = null!;

        [Required]
        public Role Role { get; set; }

        public string? Password { get; set; }
    }
}
