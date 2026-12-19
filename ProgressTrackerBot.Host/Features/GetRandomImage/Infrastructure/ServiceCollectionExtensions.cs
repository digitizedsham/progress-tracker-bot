using ProgressTrackerBot.Host.Features.GetRandomImage.Handlers;
using ProgressTrackerBot.Host.Telegram;

namespace ProgressTrackerBot.Host.Features.GetRandomImage.Infrastructure;

internal static class ServiceCollectionExtensions
{
    public static void AddGetRandomImageFeature(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IMessageCommandHandler, GetRandomImageCommandHandler>();
    }
}
