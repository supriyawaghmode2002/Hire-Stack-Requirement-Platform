using ERPEmployeeManagementmvc.Models;
using System.Collections.Generic;

namespace ERPEmployeeManagementMVC.Models;

    public class Technology
    {
        public int TechnologyId { get; set; }
        public string? TechnologyName { get; set; }

        public ICollection<JobApplication>? JobApplications { get; set; }
    }
