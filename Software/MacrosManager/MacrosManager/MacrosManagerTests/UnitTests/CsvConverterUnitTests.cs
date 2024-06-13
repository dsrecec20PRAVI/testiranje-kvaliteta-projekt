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

            // Act
            Action action = () => CsvConverter<BiometricsLog>.Convert(log, columnNames);
            
            // Assert
            Assert.Throws<ArgumentException>(action);
        }
    }
}
