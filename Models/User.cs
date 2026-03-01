using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagement.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; }  // Admin / Employee

        public bool IsActive { get; set; } = true;
    }
}