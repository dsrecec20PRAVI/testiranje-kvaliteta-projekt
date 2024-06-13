using BusinessLayer.CsvConverters;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests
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
    }
}
