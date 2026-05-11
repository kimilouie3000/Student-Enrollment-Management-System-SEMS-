using Microsoft.Extensions.Logging;
using SEMS.Domain.Interfaces;

namespace SEMS.Infrastructure.Email;

public sealed class ConsoleEmailSender(ILogger<ConsoleEmailSender> logger) : IEmailSender
{
    public Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Email queued to {To}: {Subject} - {Body}", to, subject, htmlBody);
        return Task.CompletedTask;
    }
}
