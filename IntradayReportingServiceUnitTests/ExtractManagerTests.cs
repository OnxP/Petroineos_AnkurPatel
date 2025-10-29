using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Services;
using System;
using System.Collections.Generic;

namespace Petroineos_AnkurPatel.Tests
{
   [TestClass]
    public class ExtractManagerTests
    {
        [TestMethod]
        public void AggregrateVolume_GroupsByPeriod_AndSumsVolumes_AndMapsToLocalStart()
        {
            var asOfDate = new DateTime(2025, 10, 29, 1, 0, 0);

            var list1 = PowerTrade.Create(asOfDate.Date, 3);
            list1.Periods[0].Volume = 10; 
            list1.Periods[1].Volume = -3; 
            var list2 = PowerTrade.Create(asOfDate.Date, 3);
            list1.Periods[0].Volume = 5;
            list1.Periods[1].Volume = 8; 
            list1.Periods[2].Volume = 20; 

            var trades = new List<PowerTrade>
            {
                list1,
                list2
            };
            
            var result = ExtractManager.AggregrateVolume(trades, asOfDate);

            Assert.HasCount(3, result);

            Assert.AreEqual(5, result[1], "Period 1 sum mismatch");
            Assert.AreEqual(8, result[2], "Period 2 sum mismatch");
            Assert.AreEqual(20, result[3], "Period 3 sum mismatch");
        }
    }
}
