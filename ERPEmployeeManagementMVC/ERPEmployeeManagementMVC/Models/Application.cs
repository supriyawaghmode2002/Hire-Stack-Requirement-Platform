using ERPEmployeeManagementmvc.Models;
using System;

namespace ERPEmployeeManagementMVC.Models
{
    public class Application
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int TechnologyId { get; set; }
        public string? ResumePath { get; set; }
        public DateTime? AppliedOn { get; set; }
        public DateTime? ExamCompletedOn { get; set; }
        public int? ExamScore { get; set; }
        public string? Status { get; set; }
        public Technology? Technology { get; set; }
        public User? User { get; set; }
    }
}