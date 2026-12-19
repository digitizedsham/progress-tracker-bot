using ProgressTrackerBot.Host.Features.GetRandomImage.Infrastructure;
using ProgressTrackerBot.Host.Features.MainMenu.Menu.Infrastructure;
using ProgressTrackerBot.Host.Features.MainMenu.Start.Infrastructure;
using ProgressTrackerBot.Host.Features.Notifications.Infrastructure;
using ProgressTrackerBot.Host.Features.Tracks.AddTrack.Infrastructure;
using ProgressTrackerBot.Host.Features.Tracks.EditTrack.Infrastructure;
using ProgressTrackerBot.Host.Features.Tracks.TracksList.Infrastructure;

namespace ProgressTrackerBot.Host.Features.Infrastructure;

internal static class ServiceCollectionExtensions
{
    public static void AddFeatures(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddStartFeature(configuration);
        services.AddMenuFeature(configuration);
        services.AddAddTrackFeature(configuration);
        services.AddEditTrackFeature(configuration);
        services.AddTracksListFeature(configuration);
        services.AddGetRandomImageFeature(configuration);
        services.AddNotificationsFeature(configuration);
    }
}
