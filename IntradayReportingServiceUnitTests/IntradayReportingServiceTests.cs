using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Petroineos_AnkurPatel.Tests
{
    [TestClass]
    public class IntradayReportingServiceTests
    {
        private Mock<IExtractManager> _extractMock;
        private ILogger<IntradayReportingService> _nullLogger;
        private Mock<IAppConfig> _configMock;

        [TestInitialize]
        public void Init()
        {
            _extractMock = new Mock<IExtractManager>(MockBehavior.Strict);
            _extractMock.Setup(e => e.RunExtract()).Returns(Task.CompletedTask);

            _nullLogger = new NullLogger<IntradayReportingService>();
            _configMock = new Mock<IAppConfig>(MockBehavior.Strict);
        }

        //Check the folder is created if it doesn't exist
        [TestMethod]
        public void LoadConfiguration_CreatesOutputDirectory_WhenMissing()
        {
            // Arrange
            var tempRoot = Path.Combine(Path.GetTempPath(), "SvcTest_" + Guid.NewGuid());
            var targetDir = Path.Combine(tempRoot, "Output");
            if (Directory.Exists(targetDir)) Directory.Delete(targetDir, true);

            _configMock.Setup(c => c.GetOutputDirectory).Returns(targetDir);
            _configMock.Setup(c => c.GetExtractIntervalMinutes).Returns(60); // big interval to avoid timer firing quickly

            var service = new IntradayReportingServiceHelper(_extractMock.Object, _nullLogger, _configMock.Object);

            service.LoadConfiguration();

            Assert.IsTrue(Directory.Exists(targetDir), "Service did not create the output directory.");

            if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, true);
        }
    }
}
