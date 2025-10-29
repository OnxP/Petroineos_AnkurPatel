using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Petroineos_AnkurPatel
{
    public class CsvExtractProvider : ICsvExtractProvider
    {
        private readonly IAppConfig _appConfig;
        public CsvExtractProvider(IAppConfig appConfig) => _appConfig = appConfig;
        public string GenerateExtract(Dictionary<int, double> aggregatedTrades)
        {
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmm");

            var filePath = GenerateFilePath(timestamp);
            var i = 0;
            //check if file path exists (directory exists on service start up)
            while (DoesFileExist(filePath))
            {
                //if the file exists, throw an exception however this should not happen as we are using a timestamp in the file name
                //re starts of the service can cause this and deleting won't work if the file is locked by another process
                //so adding a numbered tag to the file name would be more complex but whould ensure that the filename is always unique.
                //throw new IOException($"File already exists at path: {filePath}");
                filePath = GenerateFilePath(timestamp, ++i);
            }

            using (var writer = new StreamWriter(filePath))
            {
                writer.WriteLine("Local Time,Volume");
                foreach (var kv in aggregatedTrades.OrderBy(k => k.Key))
                {
                    writer.WriteLine($"{ConvertPeriodToTime(kv.Key):HH:mm},{kv.Value}");
                }
            }
            return filePath;
        }

        private static DateTime ConvertPeriodToTime(int key)
        {
            return DateTime.Today.AddHours(key - 2);
        }

        public string GenerateFilePath(string timestamp, int i =0)
        {
            string number = i > 0 ? $"_{i}" : string.Empty;
            string fileName = $"PowerPosition_{timestamp}{number}.csv";
            return Path.Combine(_appConfig.GetOutputDirectory, fileName);
        }

        public bool DoesFileExist(string filePath)
        {
            return File.Exists(filePath);
        }
    }
}
