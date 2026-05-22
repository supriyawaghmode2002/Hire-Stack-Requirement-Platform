namespace ERPEmployeeManagementMVC.Models
{
    public class EmailSetting
    {
        public string SmtpServer { get; set; } = string.Empty;
        public int Port { get; set; } = 0;
        public string SenderEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool EnableSsl { get; set; } = false;
    }
}