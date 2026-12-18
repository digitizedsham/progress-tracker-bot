using ProgressTrackerBot.Host.Features.MainMenu.Start.Data;
using ProgressTrackerBot.Host.Features.MainMenu.Start.Handlers;
using ProgressTrackerBot.Host.Telegram;

namespace ProgressTrackerBot.Host.Features.MainMenu.Start.Infrastructure;

internal static class ServiceCollectionExtensions
{
    public static void AddStartFeature(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IRegisterUserRepository, RegisterUserRepository>();

        services.AddScoped<IMessageCommandHandler, StartMessageCommandHandler>();
    }
}