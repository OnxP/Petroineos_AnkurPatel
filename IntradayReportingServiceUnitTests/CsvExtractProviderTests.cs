using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Petroineos_AnkurPatel;
using System;
using System.Collections.Generic;
using System.IO;

namespace Petroineos_AnkurPatel.Tests
{
    [TestClass]
    public class CsvExtractProviderTests
    {
        private string _tempDir;
        private Mock<IAppConfig> _configMock;
        private CsvExtractProvider _provider;

        [TestInitialize]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "ExtractTests_" + Guid.NewGuid());
            Directory.CreateDirectory(_tempDir);

            _configMock = new Mock<IAppConfig>(MockBehavior.Strict);
            _configMock.Setup(c => c.GetOutputDirectory).Returns(_tempDir);

            _provider = new CsvExtractProvider(_configMock.Object);
        }

        [TestCleanup]
        public void TearDown()
        {
            try
            {
                if (Directory.Exists(_tempDir))
                    Directory.Delete(_tempDir, true);
            }
            catch { /* best effort cleanup */ }
        }

        [TestMethod]
        public void GenerateExtract_CreatesCsv_WithHeader_AndOrderedRows()
        {
            // Arrange
            var data = new Dictionary<int, double>
            {
                [1] = 200,
                [2] = 50,
                [3] = 100
            };

            var path = _provider.GenerateExtract(data);

            Assert.IsTrue(File.Exists(path), $"CSV not created at {path}");

            var lines = File.ReadAllLines(path);
            Assert.IsGreaterThanOrEqualTo(2, lines.Length, "CSV should contain a header and at least one data line.");
            Assert.AreEqual("Local Time,Volume", lines[0], "Missing or incorrect header.");

            // so expected line order is 00:00, 00:30, 01:00
            Assert.AreEqual("23:00,200", lines[1]);
            Assert.AreEqual("00:00,50", lines[2]);
            Assert.AreEqual("01:00,100", lines[3]);
        }

        [TestMethod]
        public void GenerateFilePath_UsesConfiguredDirectory_AndSuffixWhenRequested()
        {
            var timestamp = "20991231_2359";

            var path1 = _provider.GenerateFilePath(timestamp);
            var path2 = _provider.GenerateFilePath(timestamp, 1);

            StringAssert.StartsWith(path1, _tempDir);
            StringAssert.EndsWith(path1, Path.Combine(_tempDir, "PowerPosition_20991231_2359.csv"));

            StringAssert.EndsWith(path2, Path.Combine(_tempDir, "PowerPosition_20991231_2359_1.csv"));
        }

        [TestMethod]
        public void DoesFileExist_WorksForExistingAndMissingFiles()
        {
            // Arrange
            var somePath = Path.Combine(_tempDir, "a.csv");
            var otherPath = Path.Combine(_tempDir, "b.csv");
            File.WriteAllText(somePath, "x");

            // Act / Assert
            Assert.IsTrue(_provider.DoesFileExist(somePath));
            Assert.IsFalse(_provider.DoesFileExist(otherPath));
        }
    }
}
