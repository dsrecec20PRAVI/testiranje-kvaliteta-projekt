using BusinessLayer.GoalAnalysisHelpers;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests.GoalAnalysisHelpersTests
{
    public class BiometricLogGraphItemConverterTests
    {
        [Fact]
        public void ConvertBiometricsLogs_ConvertsList_ReturnsGoalGraphItemList()
        {
            // Arrange
            var date = DateTime.Now;
            var biometricsLogs = new List<BiometricsLog>
            {
                new BiometricsLog { value = 10, date = date },
                new BiometricsLog { value = 20, date = date }
            };

            List<GoalGraphItem> expectedResult = new List<GoalGraphItem>
            {
                new GoalGraphItem(10, date),
                new GoalGraphItem(20, date)
            };

            // Act
            var result = BiometricLogGraphItemConverter.ConvertBiometricsLogs(biometricsLogs);

            // Assert
            Assert.Equal(expectedResult.ToString(), result.ToString());
        }
    }
}
