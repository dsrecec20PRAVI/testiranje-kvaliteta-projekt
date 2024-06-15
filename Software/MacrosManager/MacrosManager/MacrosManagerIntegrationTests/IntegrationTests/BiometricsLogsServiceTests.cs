using BusinessLayer.Services;
using DataLayer;
using MacrosManagerIntegrationTests.DatabaseManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerIntegrationTests.IntegrationTests {
    public class BiometricsLogsServiceTests {

        public BiometricsLogsServiceTests() {
            BiometricsLogsDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void GetAll_WhenCalled_ReturnsAllBiometricsLogs() {
            // Arrange
            var biometricsLogsService = new BiometricsLogsService(); // Replace with your actual service instance
            BiometricsLogsDatabaseManager.Instance.Clear(); // Clear existing data
            BiometricsLogsDatabaseManager.Instance.AddMockData(); // Add mock data

            // Act
            var result = biometricsLogsService.GetAll().Where<BiometricsLog>(biometricLog => biometricLog.id > 479).ToList<BiometricsLog>();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result.Count);
                                           
            Assert.Contains(result, log => log.id == 480);
            Assert.Contains(result, log => log.id == 481);

            // Clean up
            BiometricsLogsDatabaseManager.Instance.Clear();
        }
    }
}
