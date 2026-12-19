namespace ProgressTrackerBot.Host.Features.Notifications.Data;

internal interface INotificationsCleanerRepository
{
    public Task<int> RemoveOutdatedNotifications(DateTime boundaryDateTime, int limit = 100);
}