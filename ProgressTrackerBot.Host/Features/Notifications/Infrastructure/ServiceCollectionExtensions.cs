using ProgressTrackerBot.Host.Features.Notifications.BackgroundWorkers;
using ProgressTrackerBot.Host.Features.Notifications.Data;

namespace ProgressTrackerBot.Host.Features.Notifications.Infrastructure;

internal static class ServiceCollectionExtensions
{
    public static void AddNotificationsFeature(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<INotificationsSchedulerRepository, NotificationsSchedulerRepository>();
        services.AddSingleton<INotificationsCleanerRepository, NotificationsCleanerRepository>();
        services.AddSingleton<INotificationsSenderRepository, NotificationsSenderRepository>();
        services.AddHostedService<NotificationsScheduler>();
        services.AddHostedService<NotificationsSender>();
        services.AddHostedService<NotificationsCleaner>();
    }
}
