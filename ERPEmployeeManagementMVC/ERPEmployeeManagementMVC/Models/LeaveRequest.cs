using ERPEmployeeManagementmvc.Models;
using System;

namespace ERPEmployeeManagementMVC.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string LeaveType { get; set; } = string.Empty; // e.g., Sick, Casual, Paid
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public string? Reason { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation
        public virtual User User { get; set; } = null!;
    }
}