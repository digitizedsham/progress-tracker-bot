using ProgressTrackerBot.Host.Entities.Tracks;

namespace ProgressTrackerBot.Host.Features.Notifications.Data.Models;

internal class TrackInfoModel
{
    public long TrackId { get; set; }

    public long UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool SoundOn { get; set; }

    public TrackMonth[] TrackMonths { get; set; } = [];
}
