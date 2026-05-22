using System;
using System.ComponentModel.DataAnnotations;

namespace ERPEmployeeManagementMVC.Models
{
    public class Exam
    {
        [Key]
        public int ExamId { get; set; }

        [Required]
        public string ExamName { get; set; } = string.Empty;

        public DateTime ExamDate { get; set; }

        // Optional: link to technology or user
        public int TechnologyId { get; set; }
        // public Technology? Technology { get; set; }
    }
}

