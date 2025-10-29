using Microsoft.Extensions.Logging;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Polly;
using Polly.Retry;

namespace Petroineos_AnkurPatel
{
    public class ExtractManager : IExtractManager
    {
        PowerService PowerService = new PowerService();
        private readonly ICsvExtractProvider _csvExtractProvider;
        private readonly ILogger<ExtractManager> _logger;

        public AsyncRetryPolicy RetryPolicy { get; set; }

        public ExtractManager(ICsvExtractProvider provider, ILogger<ExtractManager> logger) 
        { 
            _csvExtractProvider = provider;
            _logger = logger;
            RetryPolicy = Policy
            .Handle<PowerServiceException>()
            //normally for web requests we would want an exponential backoff retry policy to handle transient errors, however a simple delay for 1 sec should be ok here.
            .WaitAndRetryAsync(10, retryAttempt => TimeSpan.FromSeconds(1), (exception, timeSpan, retryCount, context) =>
            {
                _logger.LogWarning($"Retry {retryCount} after {timeSpan.TotalSeconds} seconds due to: {exception.Message}");
            });
        }

        public async Task RunExtract()
        {
            var asOfDate = DateTime.Now.Date.AddHours(1);//needed as local start time is 11pm for the next day.
            var trades = await RetryPolicy.ExecuteAsync(async () =>
            {
                return await PowerService.GetTradesAsync(asOfDate);
            });
            var aggregatedTrades = AggregrateVolume(trades, asOfDate);
            var csvPath = _csvExtractProvider.GenerateExtract(aggregatedTrades);
            _logger.LogInformation($"Extract complete. Output file: {csvPath}");
        }

        public static Dictionary<int, double> AggregrateVolume(IEnumerable<PowerTrade> trades,DateTime asOfDate)
        {
            return trades
                .SelectMany(t => t.Periods)
                .GroupBy(p => p.Period)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.Volume));
        }
    }
}
