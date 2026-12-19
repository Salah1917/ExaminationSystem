using ExamSystem.Application.Interfaces.Email;
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Infrastructure.Services.Email
{
    /// <summary>
    /// SMTP email sender using MailKit. Reads SMTP settings from constructor
    /// parameters (populated from appsettings "Email:Smtp" section).
    /// Logs delivery events without logging message bodies.
    /// </summary>
    public class SmtpEmailSender : IEmailSender
    {
        private readonly string _host;
        private readonly int _port;
        private readonly string _username;
        private readonly string _password;
        private readonly string _fromEmail;
        private readonly string _fromName;
        private readonly bool _useSsl;
        private readonly ILogger<SmtpEmailSender> _logger;

        public SmtpEmailSender(
            string host,
            int port,
            string username,
            string password,
            string fromEmail,
            string fromName,
            bool useSsl,
            ILogger<SmtpEmailSender> logger)
        {
            _host = host;
            _port = port;
            _username = username;
            _password = password;
            _fromEmail = fromEmail;
            _fromName = fromName;
            _useSsl = useSsl;
            _logger = logger;
        }

        public async Task SendEmailAsync(
            string to,
            string subject,
            string body,
            bool isHtml = false,
            CancellationToken cancellationToken = default)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_fromName, _fromEmail));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart(isHtml ? "html" : "plain") { Text = body };

            using var client = new SmtpClient();
            await client.ConnectAsync(
                _host,
                _port,
                _useSsl,
                cancellationToken);

            if (!string.IsNullOrEmpty(_username))
            {
                await client.AuthenticateAsync(
                    _username,
                    _password,
                    cancellationToken);
            }

            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            _logger.LogInformation(
                "SMTP email sent to {To} with subject {Subject}",
                to,
                subject);
        }
    }
}
