using System;
using System.Configuration;

namespace Petroineos_AnkurPatel
{
    public class AppConfig : IAppConfig
    {
        public string GetOutputDirectory => ConfigurationManager.AppSettings["OutputDirectory"] ?? throw new NullReferenceException("Missing configuration: OutputDirectory");
        public int GetExtractIntervalMinutes
        {
            get
            {
                var intervalStr = ConfigurationManager.AppSettings["ExtractIntervalMinutes"];
                if (string.IsNullOrEmpty(intervalStr))
                {
                    throw new NullReferenceException("Missing configuration: ExtractIntervalMinutes");
                }
                else
                {
                    if (!int.TryParse(intervalStr, out int interval) || interval <= 0)
                    {
                        throw new InvalidCastException("Invalid or missing configuration: ExtractIntervalMinutes");
                    }
                    return interval;
                }
            }
        }
    }
}

