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
    }
}
