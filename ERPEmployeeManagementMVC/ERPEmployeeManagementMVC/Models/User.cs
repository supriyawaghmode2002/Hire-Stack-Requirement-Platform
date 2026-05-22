using System;
using System.Collections.Generic;

namespace ERPEmployeeManagementMVC.Models;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string MobileNumber { get; set; } = null!;

    public string? Address { get; set; }

    public string Role { get; set; } = null!;

    public bool IsEmployee { get; set; }

    public DateTime? JoinedOn { get; set; }

    public virtual ICollection<JobApplication> JobApplications { get; set; }
            = new List<JobApplication>();

    public virtual ICollection<LeaveRequest> LeaveRequests { get; set; }
        = new List<LeaveRequest>();

    //public virtual ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
}
