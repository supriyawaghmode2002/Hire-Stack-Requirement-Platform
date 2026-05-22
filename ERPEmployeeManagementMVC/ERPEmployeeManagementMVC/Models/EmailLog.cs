using System;
using System.Collections.Generic;

namespace ERPEmployeeManagementMVC.Models
{
    public partial class EmailLog
    {
        public int Id { get; set; }
        
       
        public string Email { get; set; } = null!;

        public DateTime SentDate { get; set; }
    }
}
