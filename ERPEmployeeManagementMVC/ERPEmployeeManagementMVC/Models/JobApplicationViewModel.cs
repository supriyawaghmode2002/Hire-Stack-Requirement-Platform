namespace ERPEmployeeManagementMVC.Models
{
    public class JobApplicationViewModel
    {
        public int JobApplicationId { get; set; }
        public string UserFullName { get; set; } = "Unknown";
        public string UserEmail { get; set; } = "-";
        public string TechnologyName { get; set; } = "-";
        public int? ExamScore { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime? AppliedOn { get; set; }
        public DateTime? ExamCompletedOn { get; set; }
        public string? ResumePath { get; set; }
    }
}