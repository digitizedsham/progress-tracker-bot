namespace ProgressTrackerBot.Host.Common.SvgToPngConverter.Infrastructure;

internal static class ServiceCollectionExtensions
{
    public static void AddSvgToPngConverter(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ISvgToPngConverter, SvgToPngConverter>();
    }
}