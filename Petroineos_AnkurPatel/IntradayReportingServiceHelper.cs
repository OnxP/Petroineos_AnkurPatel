using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace Petroineos_AnkurPatel
{
    public class IntradayReportingServiceHelper : IDisposable
    {
        private System.Threading.Timer _timer;
        private int _intervalMinutes;
        private string _outputDirectory;
        private readonly ILogger<IntradayReportingService> _logger;
        private readonly IExtractManager _extractManager;
        private readonly IAppConfig _appConfig;
        public IntradayReportingServiceHelper(IExtractManager extractManager, ILogger<IntradayReportingService> logger, IAppConfig appConfig)
        {
            _logger = logger;
            _extractManager = extractManager;
            _appConfig = appConfig;
        }

        public async void Start(string[] args)
        {
            try
            {
                _logger.LogInformation("Service starting...");
                LoadConfiguration();
                _logger.LogInformation($"Service started. Extract interval = {_intervalMinutes} min, Output = {_outputDirectory}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error on start: {ex}");
                throw;
            }

            try
            {
                await PerformExtract();
                StartTimer();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error on initial extract: {ex}");
                throw;
            }
        }

        private void StartTimer()
        {
            var intervalMs = TimeSpan.FromMinutes(_intervalMinutes).TotalMilliseconds;
            _timer = new System.Threading.Timer(PerformExtract, null, (int)intervalMs, (int)intervalMs);
        }

        private async Task PerformExtract()
        {
            _logger.LogInformation($"Performing Extract at {DateTime.Now:HH:mm:ss.fff}");
            var watch = new Stopwatch();
            watch.Start();
            await _extractManager.RunExtract();
            watch.Stop();
            _logger.LogInformation($"Extract Completed at {DateTime.Now:HH:mm:ss.fff} - Elapsed Time: {watch.ElapsedMilliseconds}ms");
        }

        private async void PerformExtract(object state)
        {
            await PerformExtract();
        }

        public void LoadConfiguration()
        {
            _outputDirectory = _appConfig.GetOutputDirectory;
            _intervalMinutes = _appConfig.GetExtractIntervalMinutes;

            if (!Directory.Exists(_outputDirectory))
                Directory.CreateDirectory(_outputDirectory);

        }        
        public void Dispose()
        {
            _logger.LogInformation("Service stopping...");
            _timer?.Dispose();
            _logger.LogInformation("Service stopped.");
        }
    }
}
