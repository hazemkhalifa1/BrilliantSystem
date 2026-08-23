namespace BrilliantSystem.Infrastructure.Services;

/// <summary>
/// Abstraction over the SMTP e-mail delivery used by the EmailChannel
/// strategy. Lives in Infrastructure because no Application code depends
/// on it directly — it is consumed only by the email channel.
/// </summary>
public interface IEmailService
{
    Task SendAsync(string to, string subject, string body, CancellationToken ct = default);
}
