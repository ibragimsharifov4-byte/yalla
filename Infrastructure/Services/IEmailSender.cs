namespace Infrastructure.Services;

public interface IEmailSender
{
    Task SendEmail(string to, string subject, string message, CancellationToken cancellationToken = default);
}
