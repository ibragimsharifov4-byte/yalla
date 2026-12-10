using System.Net;
using Microsoft.Extensions.Configuration;
using System.Net.Mail;

namespace Infrastructure.Services;

public class EmailSender(IConfiguration configuration) : IEmailSender
{
    public async Task SendEmail(string to, string subject, string message, CancellationToken cancellationToken = default)
    {
        var host = configuration["Email:Host"];
        var username = configuration["Email:Username"];
        var password = configuration["Email:Password"];
        var from = configuration["Email:From"];
        int.TryParse(configuration["Email:Port"], out var port);

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(from) || port <= 0)
        {
            throw new InvalidOperationException("Email settings are not configured in appsettings.json.");
        }

        using var mail = new MailMessage(from, to, subject, message);
        using var client = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(username, password),
            EnableSsl = true
        };

        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(mail, cancellationToken);
    }
}
