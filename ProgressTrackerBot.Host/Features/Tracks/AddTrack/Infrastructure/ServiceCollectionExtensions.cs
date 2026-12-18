using ProgressTrackerBot.Host.Features.Tracks.AddTrack.Data;
using ProgressTrackerBot.Host.Features.Tracks.AddTrack.Handlers;
using ProgressTrackerBot.Host.Telegram;

namespace ProgressTrackerBot.Host.Features.Tracks.AddTrack.Infrastructure;

internal static class ServiceCollectionExtensions
{
    public static void AddAddTrackFeature(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAddTrackRepository, AddTrackRepository>();
        
        services.AddScoped<ICallbackQueryCommandHandler, AddTrackCallbackQueryCommandHandler>();
        services.AddScoped<IMessageCommandHandler, AddNameOfTrackMessageCommandHandler>();
    }
}