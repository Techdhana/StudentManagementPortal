using System.ComponentModel.DataAnnotations;

namespace StudentManagementPortal.Data.Entities
{
    public class User
    {
        [Key]
        public Guid UserId { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; }  // Admin, Teacher, Student

        public string Email { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
