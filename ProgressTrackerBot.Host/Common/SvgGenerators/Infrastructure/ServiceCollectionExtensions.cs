namespace ProgressTrackerBot.Host.Common.SvgGenerators.Infrastructure;

internal static class ServiceCollectionExtensions
{
    public static void AddSvgGenerators(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IThreeMonthsSvgGenerator, ThreeMonthsSvgGenerator>();
    }
}