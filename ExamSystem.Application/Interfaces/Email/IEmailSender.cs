using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.Interfaces.Email
{
    /// <summary>
    /// Abstraction for sending email messages. Implementations may route to an
    /// SMTP server (production), a local pickup directory, or a no-op adapter
    /// for development. Never log or return message bodies containing OTPs or
    /// reset tokens.
    /// </summary>
    public interface IEmailSender
    {
        /// <summary>
        /// Sends an email message asynchronously.
        /// </summary>
        /// <param name="to">Recipient email address.</param>
        /// <param name="subject">Email subject line.</param>
        /// <param name="body">Email body content.</param>
        /// <param name="isHtml">Whether the body is HTML.</param>
        /// <param name="cancellationToken"></param>
        Task SendEmailAsync(
            string to,
            string subject,
            string body,
            bool isHtml = false,
            CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Email configuration options bound from appsettings "Email" section.
    /// No secrets are stored in source control; provide via user secrets or
    /// environment variables in production.
    /// </summary>
    public class EmailOptions
    {
        /// <summary>Delivery provider: "Smtp" or "NoOp" (default for dev).</summary>
        public string Provider { get; set; } = "NoOp";

        /// <summary>SMTP-specific settings used when Provider == "Smtp".</summary>
        public SmtpOptions Smtp { get; set; } = new();
    }

    /// <summary>
    /// SMTP delivery settings.
    /// </summary>
    public class SmtpOptions
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = "ExamSystem";
        public bool UseSsl { get; set; } = true;
    }
}
