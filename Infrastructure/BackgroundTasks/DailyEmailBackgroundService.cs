using Infrastructure.Services;
using Infrastructure.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundTasks;

public class DailyEmailBackgroundService(
    IServiceScopeFactory scopeFactory,
    IEmailSender emailSender,
    ILogger<DailyEmailBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.Now;
            var nextRun = now.Date.AddHours(9);
            if (now >= nextRun)
                nextRun = nextRun.AddDays(1);

            var delay = nextRun - now;
            logger.LogInformation("Next daily email is scheduled for {NextRun}", nextRun);

            await Task.Delay(delay, stoppingToken);

            try
            {
                using var scope = scopeFactory.CreateScope();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
                var user = await userManager.Users
                    .Where(x => x.Email != null && x.Email != "")
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync(stoppingToken);

                if (user?.Email != null)
                {
                    await emailSender.SendEmail(
                        user.Email,
                        "Доброе утро от YallaDelivery!",
                        "Доброе утро! Желаем вам продуктивного дня. Спасибо, что пользуетесь YallaDelivery!",
                        stoppingToken);

                    logger.LogInformation("Daily email sent to {Email}", user.Email);
                }
                else
                {
                    logger.LogWarning("Daily email was not sent because no registered user with an email was found.");
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while sending the daily email.");
            }
        }
    }
}
