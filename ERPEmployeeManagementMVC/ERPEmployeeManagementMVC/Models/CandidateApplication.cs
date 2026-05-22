using System;

namespace ERPEmployeeManagementMVC.Models
{
    public class CandidateApplication
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? MobileNumber { get; set; }
        public string? Technology { get; set; }
        public int Score { get; set; }
        public string? Status { get; set; }
        public DateTime AppliedDate { get; set; }
        public string? ResumeFilePath { get; set; }
        public string? HRRemark { get; set; }
    }
}