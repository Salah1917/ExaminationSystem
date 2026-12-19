using ExamSystem.Application.Interfaces.Email;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Infrastructure.Services.Email
{
    /// <summary>
    /// No-op email sender for local development. Logs that an email *would* be
    /// sent (recipient and subject only) without delivering it and without
    /// logging message bodies that may contain OTPs or reset tokens.
    /// </summary>
    public class NoOpEmailSender : IEmailSender
    {
        private readonly ILogger<NoOpEmailSender> _logger;

        public NoOpEmailSender(ILogger<NoOpEmailSender> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(
            string to,
            string subject,
            string body,
            bool isHtml = false,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "NoOp email sender: would send email to {To} with subject {Subject} (content not delivered)",
                to,
                subject);
            return Task.CompletedTask;
        }
    }
}
