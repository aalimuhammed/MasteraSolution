using Mastera.Application.Abstraction;
using Mastera.Infrastructure.Setting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;

namespace Mastera.Infrastructure.Services
{
    internal class EmailServices : IEmailServices
    {
        private readonly ILogger<EmailServices> _logger;
        private readonly EmailSettings _emailSettings;
        public EmailServices(
            ILogger<EmailServices> logger,
            IOptions<EmailSettings> emailSettings)
        {
            _logger = logger;
            _emailSettings = emailSettings.Value;
        }

        public async Task<bool> SendEmailAsync(
            string toEmail, 
            string subject, 
            string body,
            bool ccIncluded,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_emailSettings.DisplayName, _emailSettings.Mail));
                message.To.Add(new MailboxAddress("", toEmail));

                if (ccIncluded)
                {
                    message.Cc.Add(new MailboxAddress("", "abdelrahman.ali@siac-construction.com"));
                    message.Cc.Add(new MailboxAddress("", "karim.mousa@siac-construction.com"));
                }
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = body
                };
                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(_emailSettings.Host, _emailSettings.Port, false, cancellationToken);
                    await client.AuthenticateAsync(_emailSettings.Mail, _emailSettings.Password, cancellationToken);
                    await client.SendAsync(message, cancellationToken);
                    await client.DisconnectAsync(true, cancellationToken);
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("An Error Occured while sending an email", ex);
            }
        }
    }
}
