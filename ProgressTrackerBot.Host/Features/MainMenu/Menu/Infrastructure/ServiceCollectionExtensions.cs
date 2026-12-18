using ProgressTrackerBot.Host.Features.MainMenu.Menu.Handlers;
using ProgressTrackerBot.Host.Telegram;

namespace ProgressTrackerBot.Host.Features.MainMenu.Menu.Infrastructure;

internal static class ServiceCollectionExtensions
{
    public static void AddMenuFeature(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ICallbackQueryCommandHandler, MenuCallbackQueryCommandHandler>();
        services.AddScoped<ICallbackQueryCommandHandler, NewMessageMenuCallbackQueryCommandHandler>();
    }
}