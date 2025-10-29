using System;
using System.Collections.Generic;

namespace Petroineos_AnkurPatel
{
    public interface ICsvExtractProvider
    {
        string GenerateExtract(Dictionary<int, double> aggregatedTrades);
    }
}
