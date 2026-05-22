namespace ERPEmployeeManagementmvc.Models
{
    public class Candidate
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
        public string? ExamToken { get; set; }
    }
}
