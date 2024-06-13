using BusinessLayer.CsvConverters;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests.CsvHelpersTests
{
    public class CsvConverterUnitTests
    {
        [Fact]
        public void Convert_GivenNullIsPassed_ThrowsArgumentException()
        {
            // Arrange
            List<BiometricsLog> log = null;
            var columnNames = new[] { "date", "weight" };
            Action action = () => CsvConverter<BiometricsLog>.Convert(log, columnNames);

            // Act
            // Assert
            Assert.Throws<ArgumentException>(action);
        }


        [Fact]
        public void Convert_GivenEmptyListIsPassed_ThrowsArgumentException()
        {
            // Arrange
            List<BiometricsLog> log = new List<BiometricsLog>();
            var columnNames = new[] { "date", "weight" };
            Action action = () => CsvConverter<BiometricsLog>.Convert(log, columnNames);

            // Act
            // Assert
            Assert.Throws<ArgumentException>(action);
        }

        [Fact]
        public void Convert_GivenListWithObjectsAndOneWrongColumnNameArePassed_ReturnsValidCsvString()
        {
            // Arrange
            DateTime date = DateTime.Now;
            List<BiometricsLog> log = GetBiometricsLogs(date);
            var columnNames = new[] { "date", "value", "wrongColumn" };
            var expectedCsvString = $"date,value,wrongColumn\r\n{date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)},75.5,\r\n{date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)},80.2,\r\n{date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)},70.8,\r\n";

            // Act
            var csvString = CsvConverter<BiometricsLog>.Convert(log, columnNames);

            // Assert
            Assert.Equal(expectedCsvString, csvString);
        }

        [Fact]
        public void Convert_GivenListWithObjectsAndColumnNameWhichHasNullValueAndComplexObjectArePassed_ReturnsValidCsvStringWithEmptyData()
        {
            // Arrange
            DateTime date = DateTime.Now;
            List<BiometricsLog> log = GetBiometricsLogs(date);
            var columnNames = new[] { "Biometric" };
            var expectedCsvString = $"Biometric\r\nWeight\r\n\r\n\r\n";

            // Act
            var csvString = CsvConverter<BiometricsLog>.Convert(log, columnNames);

            // Assert
            Assert.Equal(expectedCsvString, csvString);
        }

        public List<BiometricsLog> GetBiometricsLogs(DateTime date)
        {
            List<BiometricsLog> biometricsLogs = new List<BiometricsLog>
            {
                new BiometricsLog
                {
                    id = 1,
                    date = date,
                    value = 75.5m,
                    idUser = 123,
                    idBiometrics = 456,
                    Biometric = new Biometric{ name = "Weight" }

                },
                new BiometricsLog
                {
                    id = 2,
                    date = date,
                    value = 80.2m,
                    idUser = 456,
                    idBiometrics = 789,
                    Biometric = null

                },
                new BiometricsLog
                {
                    id = 3,
                    date = date,
                    value = 70.8m,
                    idUser = 789,
                    idBiometrics = 123,
                    Biometric = null
                }
            };

            return biometricsLogs;
        }
    }
}
