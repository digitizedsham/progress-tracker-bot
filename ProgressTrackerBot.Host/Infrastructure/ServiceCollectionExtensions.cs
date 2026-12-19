using ProgressTrackerBot.Host.Common.Infrastructure;
using ProgressTrackerBot.Host.Features.Infrastructure;
using ProgressTrackerBot.Host.Telegram.Infrastructure;
using Serilog;

namespace ProgressTrackerBot.Host.Infrastructure;

internal static class ServiceCollectionExtensions
{
    public static void AddAllServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSerilog();
        services.AddNpgsql(configuration);
        services.AddTelegram(configuration);

        services.AddFeatures(configuration);
        services.AddCommon(configuration);
    }

    private static void AddNpgsql(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentException("Не указана строка соединения с базой данных.");

        services.AddNpgsqlDataSource(connectionString);
    }
}
