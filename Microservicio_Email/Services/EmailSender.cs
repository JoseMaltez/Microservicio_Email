using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using Microservicio_Email.Models;

namespace Microservicio_Email.Services
{
    public class EmailSender
    {
        private readonly SmtpOptions _options;

        public EmailSender(IOptions<SmtpOptions> options)
        {
            _options = options.Value;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            using var client = new SmtpClient(_options.Host, _options.Port)
            {
                Credentials = new NetworkCredential(_options.User, _options.Password),
                EnableSsl = _options.EnableSsl
            };

            var mail = new MailMessage
            {
                From = new MailAddress(_options.From, _options.DisplayName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(to);

            await client.SendMailAsync(mail);
        }
    }
}
