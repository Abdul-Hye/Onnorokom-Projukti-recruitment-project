using System;
using System.ComponentModel.DataAnnotations;
using AssignmentApi.Models;

namespace AssignmentApi.Dtos
{
    public class RegisterRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        public string FullName { get; set; } = null!;

        [Required]
        public Role Role { get; set; }
    }
}
