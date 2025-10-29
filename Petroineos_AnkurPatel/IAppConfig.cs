using System.Collections.Generic;
using System.IO;

namespace Petroineos_AnkurPatel
{
    public interface IAppConfig
    {
        string GetOutputDirectory { get; }
        int GetExtractIntervalMinutes { get; }
    }
}

