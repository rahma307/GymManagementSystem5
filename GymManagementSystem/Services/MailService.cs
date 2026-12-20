
using GymManagementSystem.Service.Contract;
using GymManagementSystem.Settings;
using GymManagementSystem.Templates;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit;

namespace GymManagementSystem.Services
{
    public class MailService : GymManagementSystem.Service.Contract.IMailService
    {
        private readonly MailSettings _Settings;
        public MailService(IOptions<MailSettings> options)
        {
            _Settings = options.Value;
        }
        public async Task SendEmail(Email email)
        {
            var mail = new MimeMessage();

            mail.To.Add(MailboxAddress.Parse(email.To));

            mail.From.Add(new MailboxAddress(
                _Settings.DisplayName,
                _Settings.Email
            ));

            mail.Subject = email.Subject;

            mail.Body = new TextPart("html")
            {
                Text = email.Body
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _Settings.Host,
                _Settings.Port,
                MailKit.Security.SecureSocketOptions.StartTls
            );

            await smtp.AuthenticateAsync(
                _Settings.Email,
                _Settings.Password
            );

            await smtp.SendAsync(mail);

            await smtp.DisconnectAsync(true);
        }
    }
}

