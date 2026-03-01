using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeLeaveManagement.Models
{
    public class LeaveRequest
    {
        [Key]
        public int LeaveRequestId { get; set; }

        // Foreign Key to Employee
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime ToDate { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";
        // Pending / Approved / Rejected

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Admin who reviewed
        public int? ReviewedBy { get; set; }

        public DateTime? ReviewedAt { get; set; }

        // Navigation Property
        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }
    }
}