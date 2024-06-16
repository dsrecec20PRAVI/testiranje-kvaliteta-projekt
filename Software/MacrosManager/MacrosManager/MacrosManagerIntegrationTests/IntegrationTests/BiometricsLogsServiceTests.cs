using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using EntityLayer.Singletons;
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

        [Fact]
        public void GetAllFromUser_WhenCalledWithValidUserId_ReturnsBiometricsLogsForUser() {
            // Arrange
            var biometricsLogsService = new BiometricsLogsService();
            BiometricsLogsDatabaseManager.Instance.Clear();
            BiometricsLogsDatabaseManager.Instance.AddMockData();

            int userId = 13;

            // Act
            var result = biometricsLogsService.GetAllFromUser(userId).Where<BiometricsLog>(biometricLog => biometricLog.id > 479).ToList<BiometricsLog>();

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Equal(5, result.Count);

            // Check if all returned logs belong to the specified user
            Assert.True(result.All(log => log.idUser == userId));

            // Clean up
            BiometricsLogsDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void GetAllFromUser_WhenCalledWithInvalidUserId_ReturnsEmptyList() {
            // Arrange
            var biometricsLogsService = new BiometricsLogsService();
            BiometricsLogsDatabaseManager.Instance.Clear(); // Clear existing data
            BiometricsLogsDatabaseManager.Instance.AddMockData(); // Add mock data

            int userId = 999; // Invalid user ID that does not exist in the mock data

            // Act
            var result = biometricsLogsService.GetAllFromUser(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            // Clean up
            BiometricsLogsDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void GetAllBiometricsLogs_WhenCalled_ReturnsAllBiometricsLogs() {
            // Arrange
            var biometricsLogsService = new BiometricsLogsService();
            BiometricsLogsDatabaseManager.Instance.Clear(); // Clear existing data
            BiometricsLogsDatabaseManager.Instance.AddMockData(); // Add mock data

            // Act
            var result = biometricsLogsService.GetAllBiometricsLogs().Where<BiometricsLog>(biometricLog => biometricLog.id > 479).ToList<BiometricsLog>(); ;

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Equal(5, result.Count); // Assuming there are 5 biometrics logs in the mock data

            // Clean up
            BiometricsLogsDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void GetAllBiometricsLogs_WhenNoData_ReturnsEmptyList() {
            // Arrange
            var biometricsLogsService = new BiometricsLogsService();
            BiometricsLogsDatabaseManager.Instance.Clear(); // Clear existing data

            // Act
            var result = biometricsLogsService.GetAllBiometricsLogs().Where<BiometricsLog>(biometricLog => biometricLog.id > 479).ToList<BiometricsLog>(); ;

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            // Clean up
            BiometricsLogsDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void Add_WhenCalledWithValidBiometricsLog_AddsToRepository() {
            // Arrange
            var biometricsLogsService = new BiometricsLogsService();
            BiometricsLogsDatabaseManager.Instance.Clear(); // Clear existing data

            var newBiometricsLog = new BiometricsLog {
                date = new DateTime(2024, 1, 5),
                value = 75.0M,
                idUser = 13,
                idBiometrics = 1
            };

            // Act
            biometricsLogsService.Add(newBiometricsLog);

            // Assert
            var result = biometricsLogsService.GetAllBiometricsLogs();
            Assert.NotNull(result);
            Assert.Contains(result, log => log.id == 480);

            // Clean up
            BiometricsLogsDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void Update_WhenCalledWithValidBiometricsLog_UpdatesInRepository() {
            // Arrange
            var biometricsLogsService = new BiometricsLogsService();
            BiometricsLogsDatabaseManager.Instance.Clear(); // Clear existing data
            BiometricsLogsDatabaseManager.Instance.AddMockData(); // Add mock data

            var biometricsLogToUpdate = new BiometricsLog {
                id = 480, // Existing ID in mock data
                date = new DateTime(2024, 1, 5),
                value = 75.0M,
                idUser = 13,
                idBiometrics = 1
            };

            // Act
            biometricsLogsService.Update(biometricsLogToUpdate);

            // Assert
            var updatedLog = biometricsLogsService.GetAllBiometricsLogs().FirstOrDefault(log => log.id == 480);
            Assert.NotNull(updatedLog);
            Assert.Equal(new DateTime(2024, 1, 5), updatedLog.date); // Verify the log was updated with the new date

            // Clean up
            BiometricsLogsDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void Update_WhenCalledWithNonExistingId_ThrowsBiometricsLogsServiceUpdateException() {
            // Arrange
            var biometricsLogsService = new BiometricsLogsService();
            BiometricsLogsDatabaseManager.Instance.Clear(); // Clear existing data

            var nonExistingIdBiometricsLog = new BiometricsLog {
                id = 999, // Non-existing ID
                date = new DateTime(2024, 1, 10),
                value = 80.0M,
                idUser = 13,
                idBiometrics = 2
            };

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceUpdateException>(() => biometricsLogsService.Update(nonExistingIdBiometricsLog));
            Assert.Equal("Error updating biometrics log.", exception.Message);

            // Clean up
            BiometricsLogsDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void Delete_WhenCalledWithValidId_DeletesFromRepository() {
            // Arrange
            var biometricsLogsService = new BiometricsLogsService();
            BiometricsLogsDatabaseManager.Instance.Clear(); // Clear existing data
            BiometricsLogsDatabaseManager.Instance.AddMockData(); // Add mock data

            int biometricsLogIdToDelete = 480; // Existing ID in mock data

            // Act
            biometricsLogsService.Delete(biometricsLogIdToDelete);

            // Assert
            var deletedLog = biometricsLogsService.GetAllBiometricsLogs().FirstOrDefault(log => log.id == biometricsLogIdToDelete);
            Assert.Null(deletedLog); // Ensure the log with the given ID is deleted

            // Clean up
            BiometricsLogsDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void Delete_WhenCalledWithNonExistingId_ThrowsBiometricsLogsServiceDeleteException() {
            // Arrange
            var biometricsLogsService = new BiometricsLogsService();
            BiometricsLogsDatabaseManager.Instance.Clear(); // Clear existing data

            int nonExistingId = 999; // Non-existing ID

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceDeleteException>(() => biometricsLogsService.Delete(nonExistingId));
            Assert.Equal("Error deleting biometrics log.", exception.Message);

            // Clean up
            BiometricsLogsDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void LogAmount_WhenCalled_LogsBiometricsLog() {
            // Arrange
            var biometricsLogsService = new BiometricsLogsService();
            var biometricService = new BiometricService();
            BiometricsLogsDatabaseManager.Instance.Clear(); // Clear existing data
            BiometricsLogsDatabaseManager.Instance.AddMockData(); // Add mock data

            double amount = 10001; // Sample amount to log
            List<Biometric> biometric = biometricService.GetAll();

            // Act
            biometricsLogsService.LogAmount(amount, biometric[0]);

            // Assert
            var loggedLogs = biometricsLogsService.GetAllBiometricsLogs();

            var newlyLoggedLog = loggedLogs.Find(log => log.value == 10001m && log.idBiometrics == biometric[0].id);
            Assert.NotNull(newlyLoggedLog); // Ensure the newly logged log exists

            // Clean up
            BiometricsLogsDatabaseManager.Instance.Clear();
        }
    }
}
