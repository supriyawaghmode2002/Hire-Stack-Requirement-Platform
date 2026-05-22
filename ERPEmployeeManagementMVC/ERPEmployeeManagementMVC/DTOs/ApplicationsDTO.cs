namespace ERPEmployeeManagementmvc.DTOs
{
    public class ApplicationsDTO
    {
        public int Id { get; set; }
        public string? CandidateName { get; set; }
        public string? Email { get; set; }
        public string? ResumePath { get; set; }
        public int TechnologyId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
