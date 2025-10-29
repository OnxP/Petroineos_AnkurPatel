using Microsoft.Extensions.DependencyInjection;

namespace Petroineos_AnkurPatel
{
    public static class IntradayReportingServiceBuilder
    {
        public static IServiceCollection AddIntradayReportingService(this IServiceCollection services)
        {
            // Register IntradayReportingService related services here
            services.AddSingleton<IntradayReportingService>();
            services.AddSingleton<IExtractManager, ExtractManager>();
            services.AddSingleton<ICsvExtractProvider, CsvExtractProvider>();
            services.AddSingleton<IntradayReportingServiceHelper>();
            services.AddSingleton<IAppConfig, AppConfig>();
            return services;
        }
    }
}
