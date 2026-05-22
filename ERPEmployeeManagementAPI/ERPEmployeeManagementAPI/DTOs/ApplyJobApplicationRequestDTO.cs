namespace ERPEmployeeManagementAPI.Models
{
    public class ApplyJobApplicationRequestDto
    {
        public int TechnologyId { get; set; }

        public IFormFile Resume { get; set; }
    }
}
