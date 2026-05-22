using System;
using System.Collections.Generic;

namespace ERPEmployeeManagementAPI.Models;

public partial class JobApplication
{
    public int JobApplicationId { get; set; }

    public int UserId { get; set; }

    public int TechnologyId { get; set; }

    public string ResumePath { get; set; } = string.Empty;


    public DateTime AppliedOn { get; set; }

    public string? ExamLink { get; set; }

    public DateTime? ExamSetOn { get; set; }

    public DateTime? ExamCompletedOn { get; set; }

    public string? ExamResult { get; set; }

    public int? ExamScore { get; set; }

    public string? HrRemarks { get; set; }

    public bool? IsSelected { get; set; }

    public DateTime? ReviewedOn { get; set; }

    public DateTime? SelectionDate { get; set; }

    public string Status { get; set; } = null!;

    public virtual Technology Technology { get; set; } = null!;


    public virtual User User { get; set; } = null!;
}
