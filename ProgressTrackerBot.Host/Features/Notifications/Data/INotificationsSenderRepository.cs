using ProgressTrackerBot.Host.Features.Notifications.Data.Models;

namespace ProgressTrackerBot.Host.Features.Notifications.Data;

internal interface INotificationsSenderRepository
{
    public Task<IEnumerable<NotificationToSendModel>> GetNotificationsToSend(short limit = 100);

    public Task<TrackInfoModel> GetTrackInfo(long trackId, DateOnly date);

    public Task MarkNotificationAsSent(long notificationId);

    public Task MarkNotificationAsFailed(long notificationId, string errorMessage);

}
