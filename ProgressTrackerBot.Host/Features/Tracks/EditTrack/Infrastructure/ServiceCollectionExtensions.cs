using ProgressTrackerBot.Host.Features.Tracks.EditTrack.Data;
using ProgressTrackerBot.Host.Features.Tracks.EditTrack.Handlers;
using ProgressTrackerBot.Host.Telegram;

namespace ProgressTrackerBot.Host.Features.Tracks.EditTrack.Infrastructure;

internal static class ServiceCollectionExtensions
{
    public static void AddEditTrackFeature(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IEditTrackRepository, EditTrackRepository>();

        services.AddScoped<ICallbackQueryCommandHandler, EditTrackSettingsCallbackQueryCommandHandler>();
        services.AddScoped<ICallbackQueryCommandHandler, EditTrackReminderHourCallbackQueryCommandHandler>();
    }
}