using ERPEmployeeManagementAPI.Models;
using ERPEmployeeManagementAPI.Services.Interfaces;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

public class EmailService : IEmailService
{
    private readonly EmailSetting _settings;

    public EmailService(IOptions<EmailSetting> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var message = new MailMessage();
        message.From = new MailAddress(_settings.SenderEmail);
        message.To.Add(toEmail);
        message.Subject = subject;
        message.Body = body;
        message.IsBodyHtml = true;

        using var smtp = new SmtpClient(_settings.SmtpServer, _settings.Port)
        {
            Credentials = new NetworkCredential(
                _settings.SenderEmail,
                _settings.SenderPassword
            ),
            EnableSsl = true
        };

        await smtp.SendMailAsync(message);
    }

    public async Task SendAsync(string to, string subject, string body)
    {
        var msg = new MailMessage();
        msg.To.Add(to);
        msg.Subject = subject;
        msg.Body = body;
        msg.From = new MailAddress("yourgmail@gmail.com");

        var smtp = new SmtpClient("smtp.gmail.com", 587);
        smtp.Credentials = new NetworkCredential("yourgmail@gmail.com", "app-password");
        smtp.EnableSsl = true;

        await smtp.SendMailAsync(msg);
    }
}
