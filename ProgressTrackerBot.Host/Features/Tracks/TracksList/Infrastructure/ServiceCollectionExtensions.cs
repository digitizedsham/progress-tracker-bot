using ProgressTrackerBot.Host.Features.Tracks.TracksList.Data;
using ProgressTrackerBot.Host.Features.Tracks.TracksList.Handlers;
using ProgressTrackerBot.Host.Telegram;

namespace ProgressTrackerBot.Host.Features.Tracks.TracksList.Infrastructure;

internal static class ServiceCollectionExtensions
{
    public static void AddTracksListFeature(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITracksListRepository, TracksListRepository>();
        
        services.AddScoped<ICallbackQueryCommandHandler, TracksListCallbackQueryCommandHandler>();
    }
}