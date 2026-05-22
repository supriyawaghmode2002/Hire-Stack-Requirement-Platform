using System.ComponentModel.DataAnnotations;

namespace ERPEmployeeManagementAPI.Models
{
    public class EmailSetting
    {
        [Key]
        public int EmailSettingId { get; set; }
        public string SmtpServer { get; set; } = string.Empty;
        public int Port { get; set; }
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderPassword { get; set; } = string.Empty;
    }
}
