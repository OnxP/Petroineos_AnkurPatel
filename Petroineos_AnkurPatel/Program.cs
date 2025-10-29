using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using System.Configuration;
using System.ServiceProcess;

namespace Petroineos_AnkurPatel
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            var logFilePath = ConfigurationManager.AppSettings["LogFilePath"];
            var services = new ServiceCollection()
                .AddIntradayReportingService()
                .AddLogging(builder => builder // configure logging.
                        .SetMinimumLevel(LogLevel.Information)
                        .AddFile(logFilePath)
                    )
                    .BuildServiceProvider();

            var process = services.GetService<IntradayReportingService>();

            ServiceBase.Run(process);
        }
    }
}
