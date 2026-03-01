using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagement.Models
{
    public class AuditLog
    {
        [Key] 
        public int Id { get; set; }

        public int LeaveRequestId { get; set; }

        public string Action { get; set; }

        public int PerformedBy { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}