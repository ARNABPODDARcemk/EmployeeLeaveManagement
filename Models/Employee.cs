using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeLeaveManagement.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string Department { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Property
        [ForeignKey("UserId")]
        public User User { get; set; }

        public ICollection<LeaveRequest> LeaveRequests { get; set; }
    }
}