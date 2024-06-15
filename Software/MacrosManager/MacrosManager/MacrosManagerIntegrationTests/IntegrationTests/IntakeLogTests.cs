using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using MacrosManagerIntegrationTests.DatabaseHelpers;
using MacrosManagerIntegrationTests.DatabaseManagers;
using Moq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerIntegrationTests.IntegrationTests {
    public class IntakeLogTests {
        public IntakeLogTests() {
            IntakeLogDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void GetAll_WhenCalled_ReturnsAllIntakeLogs() {
            // Arrange
            var intakeLogService = new IntakeLogService();

            // Act
            List<IntakeLog> result = intakeLogService.GetAll();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetAll_WhenRepositoryThrowsIntakeLogException_ThrowsIntakeLogServiceException() {
            // Arrange
            var repositoryMock = new Mock<IIntakeLogRepository>();
            repositoryMock.Setup(repo => repo.GetAll()).Throws(new IntakeLogException("Repository error"));
            var intakeLogService = new IntakeLogService(repositoryMock.Object);

            // Act & Assert
            var exception = Assert.Throws<IntakeLogServiceException>(() => intakeLogService.GetAll());
            Assert.Equal("Error retrieving intake logs.", exception.Message);
        }

        [Fact]
        public void GetAll_WhenRepositoryThrowsException_ThrowsIntakeLogServiceException() {
            // Arrange
            var repositoryMock = new Mock<IIntakeLogRepository>();
            repositoryMock.Setup(repo => repo.GetAll()).Throws(new Exception("Unexpected error"));
            var intakeLogService = new IntakeLogService(repositoryMock.Object);

            // Act & Assert
            var exception = Assert.Throws<IntakeLogServiceException>(() => intakeLogService.GetAll());
            Assert.Equal("An unexpected error occurred in IntakeLogService.", exception.Message);
        }

        [Fact]
        public async Task AddRange_WhenCalled_AddsAllIntakeLogs() {
            // Arrange
            var intakeLogService = new IntakeLogService();
            var intakeLogs = new List<IntakeLog>
            {
                new IntakeLog { intakeTime = new DateTime(2024, 1, 3, 8, 0, 0), amount = 150, idTrackedItem = 2, idFood = 1, idUser = 13, idIntakeType = 1 },
                new IntakeLog { intakeTime = new DateTime(2024, 1, 3, 12, 0, 0), amount = 200, idTrackedItem = 2, idFood = 1, idUser = 13, idIntakeType = 2 }
            };

            // Act
            intakeLogService.AddRange(intakeLogs);

            // Assert
            var result = intakeLogService.GetAll();
            Assert.NotNull(result);
            Assert.Contains(result, log => log.id == 118);
            Assert.Contains(result, log => log.id == 119);
        }
    }
}
