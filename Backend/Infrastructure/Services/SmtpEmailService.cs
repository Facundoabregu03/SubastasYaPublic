using Application.Interfaces;
using Infrastructure.Settings;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit;

namespace Infrastructure.Services
{
    public class SmtpEmailService:IEmailService
    {
        private readonly EmailSettings _settings;
        public SmtpEmailService(IOptions<EmailSettings> options)
        {
            _settings=options.Value;
        }
        public async Task SendEmailAsync(string email, string subject, string htmlBody, CancellationToken ct)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderMail));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject=subject;
            message.Body= new BodyBuilder
            {
                HtmlBody = htmlBody,
            }.ToMessageBody();
            using var client =new SmtpClient();
            var secureSocketOptions = _settings.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.None;
            await client.ConnectAsync(_settings.Host, _settings.Port, secureSocketOptions, ct);
            await client.SendAsync(message,ct);
            await client.DisconnectAsync(true, ct);
        }

    }
}
