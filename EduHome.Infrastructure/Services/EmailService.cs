using EduHome.Services.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;


namespace EduHome.Services.Implaments
{
    public class EmailService : IEmailService
    {
        readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body, bool isHTML = true)
        {
            var email = _configuration["EmailSettings:SenderEmail"];
            var password = _configuration["EmailSettings:SenderPassword"];
            var port = _configuration["EmailSettings:SmtpPort"];
            var name = _configuration["EmailSettings:SenderName"];
            var server = _configuration["EmailSettings:SmtpServer"];
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(name, email));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart(isHTML ? "html" : "plain") { Text = body };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(server, Convert.ToInt32(port), SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(email, password);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
    }
}
