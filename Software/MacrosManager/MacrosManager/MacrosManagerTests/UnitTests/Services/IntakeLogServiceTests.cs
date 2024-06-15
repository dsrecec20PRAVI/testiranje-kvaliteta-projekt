using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer.Repositories;
using DataLayer;
using Moq;
using System.Collections.Generic;
using System;
using Xunit;
using DataLayer.Exceptions;
using System.Threading.Tasks;
using EntityLayer.Singletons;

namespace MacrosManagerTests.UnitTests.Services
{
    public class IntakeLogServiceTests
    {

        private readonly Mock<IIntakeLogRepository> _mockRepository;
        private readonly IntakeLogService _service;

        public IntakeLogServiceTests()
        {
            _mockRepository = new Mock<IIntakeLogRepository>();
            _service = new IntakeLogService(_mockRepository.Object);
        }

        [Fact]
        public void Constructor_WithoutArguments_InitializesRepository()
        {
            // Act
            var service = new IntakeLogService();

            // Assert
            Assert.NotNull(service);
        }

        [Fact]
        public void GetIntakeLogsByDate_MethodCanBeCalled() {
            // Arrange
            string validDate = "2024-06-15";

            try {
                // Act
                var service = new IntakeLogService();
                service.GetIntakeLogsByDate(validDate);

                // Assert
                Assert.True(true);
            } catch (Exception ex) {
                // Assert
                Assert.True(false, $"Method threw an exception: {ex.Message}");
            }
        }

        [Fact]
        public void GetIntakeLogsByDate_ReturnsLogsForGivenDate() {
            // Arrange
            string validDate = "2024-06-15";
            DateTime dateTime = DateTime.Today;
            var mockRepository = new Mock<IIntakeLogRepository>();
            var expectedLogs = new List<IntakeLog>
            {
                new IntakeLog { id = 1, intakeTime = dateTime, amount = 12 },
                new IntakeLog { id = 2, intakeTime = dateTime, amount = 13 },
                new IntakeLog { id = 3, intakeTime = dateTime, amount = 14 }
            };
            mockRepository.Setup(repo => repo.GetIntakeLogsByDate(validDate)).Returns(expectedLogs);
            var service = new IntakeLogService(mockRepository.Object);

            // Act
            var logs = service.GetIntakeLogsByDate(validDate);

            // Assert
            Assert.NotNull(logs);
            Assert.Equal(expectedLogs.Count, logs.Count);
        }

        [Fact]
        public void GetAll_ReturnsAllIntakeLogs()
        {
            // Arrange
            var intakeLogs = new List<IntakeLog>
            {
                new IntakeLog { id = 1, intakeTime = DateTime.Now, amount = 10.5m, idTrackedItem = 1, idFood = null, idUser = 1, idIntakeType = 1 },
                new IntakeLog { id = 2, intakeTime = DateTime.Now, amount = 5.2m, idTrackedItem = null, idFood = 1, idUser = 2, idIntakeType = 2 },
                new IntakeLog { id = 3, intakeTime = DateTime.Now, amount = 7.8m, idTrackedItem = 2, idFood = null, idUser = 1, idIntakeType = 1 }
            };

            _mockRepository.Setup(repo => repo.GetAll()).Returns(intakeLogs);

            // Act
            var result = _service.GetAll();

            // Assert
            Assert.Equal(intakeLogs.Count, result.Count);
        }

        [Fact]
        public void GetIntakeLogsByDate_CatchesIntakeLogServiceException_WhenRepositoryThrows() 
        {
            // Arrange
            string validDate = "2024-06-15";
            var mockRepository = new Mock<IIntakeLogRepository>();
            mockRepository.Setup(repo => repo.GetIntakeLogsByDate(validDate))
                            .Throws(new IntakeLogException("Repository exception"));

            var service = new IntakeLogService(mockRepository.Object);

            // Act & Assert
            var ex = Assert.Throws<IntakeLogException>(() => service.GetIntakeLogsByDate(validDate));

            Assert.Equal("Repository exception", ex.Message);
        }

        [Fact]
        public void GetTotalCaloriesByDate_MethodCanBeCalled() {
            // Arrange
            string date = "2024-06-15";
            var service = new IntakeLogService();

            // Act
            var calories = service.GetTotalCaloriesByDate(date);

            // Assert
            Assert.True(true, "Method executed without throwing an exception.");
        }

        [Fact]
        public void GetTotalCaloriesByDate_ReturnsCalorieSum() {
            // Arrange
            string date = "2024-06-15";

            // Act
            var result = _service.GetTotalCaloriesByDate(date);

            // Assert
            Assert.Equal(12, result);
        }

        [Fact]
        public void GetAll_ThrowsIntakeLogServiceException_WhenRepositoryThrows()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetAll()).Throws(new IntakeLogException("error fetching the data!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceException>(() => _service.GetAll());
        }

        [Fact]
        public void GetAll_ThrowsGeneralException_WhenRepositoryThrows()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetAll()).Throws(new Exception("error fetching the data!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceException>(() => _service.GetAll());
        }

        [Fact]
        public void GetAllIntakeLogs_ReturnsAllIntakeLogs()
        {
            // Arrange
            var intakeLogs = new List<IntakeLog>
            {
                new IntakeLog { id = 1, intakeTime = DateTime.Now, amount = 10.5m, idTrackedItem = 1, idFood = null, idUser = 1, idIntakeType = 1 },
                new IntakeLog { id = 2, intakeTime = DateTime.Now, amount = 5.2m, idTrackedItem = null, idFood = 1, idUser = 2, idIntakeType = 2 },
                new IntakeLog { id = 3, intakeTime = DateTime.Now, amount = 7.8m, idTrackedItem = 2, idFood = null, idUser = 1, idIntakeType = 1 }
            };

            _mockRepository.Setup(repo => repo.GetAllIntakeLogs()).Returns(intakeLogs);

            // Act
            var result = _service.GetAllIntakeLogs();

            // Assert
            Assert.Equal(intakeLogs.Count, result.Count);
        }

        [Fact]
        public void GetAllIntakeLogs_ThrowsIntakeLogServiceException_WhenRepositoryThrows()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetAllIntakeLogs()).Throws(new IntakeLogException("error fetching the data!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceException>(() => _service.GetAllIntakeLogs());
        }

        [Fact]
        public void GetAllIntakeLogs_ThrowsGeneralException_WhenRepositoryThrows()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetAllIntakeLogs()).Throws(new Exception("error fetching the data!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceException>(() => _service.GetAllIntakeLogs());
        }

        [Fact]
        public void Add_ThrowsIntakeLogServiceInsertException_WhenRepositoryThrowsException()
        {
            // Arrange
            var intakeLog = new IntakeLog { /* Initialize properties */ };
            _mockRepository.Setup(repo => repo.Add(intakeLog)).Throws(new Exception());

            // Act & Assert
            Assert.Throws<IntakeLogServiceException>(() => _service.Add(intakeLog));
        }

        [Fact]
        public void Add_ThrowsIntakeLogServiceInsertException_WhenRepositoryThrowsIntakeLogInsertException()
        {
            // Arrange
            var intakeLog = new IntakeLog { /* Initialize properties */ };
            _mockRepository.Setup(repo => repo.Add(intakeLog)).Throws(new IntakeLogInsertException("Error inserting the data!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceInsertException>(() => _service.Add(intakeLog));
        }

        [Fact]
        public void Add_AddsIntakeLog_WhenRepositoryDoesNotThrowException()
        {
            // Arrange
            var intakeLog = new IntakeLog { /* Initialize properties */ };

            // Act
            _service.Add(intakeLog);

            // Assert
            _mockRepository.Verify(repo => repo.Add(intakeLog), Times.Once);
        }

        [Fact]
        public void Update_UpdatesIntakeLog_WhenRepositoryDoesNotThrowException()
        {
            // Arrange
            var intakeLog = new IntakeLog { id = 1, intakeTime = DateTime.Now, amount = 10.5m, idTrackedItem = 1, idFood = null, idUser = 1, idIntakeType = 1 };

            // Act
            _service.Update(intakeLog);

            // Assert
            _mockRepository.Verify(repo => repo.Update(intakeLog), Times.Once);
        }

        [Fact]
        public void Update_ThrowsIntakeLogServiceUpdateException_WhenRepositoryThrowsIntakeLogUpdateException()
        {
            // Arrange
            var intakeLog = new IntakeLog { id = 1, intakeTime = DateTime.Now, amount = 10.5m, idTrackedItem = 1, idFood = null, idUser = 1, idIntakeType = 1 };
            _mockRepository.Setup(repo => repo.Update(intakeLog)).Throws(new IntakeLogUpdateException("Error updating intake log!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceUpdateException>(() => _service.Update(intakeLog));
        }

        [Fact]
        public void Update_ThrowsIntakeLogServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            var intakeLog = new IntakeLog { id = 1, intakeTime = DateTime.Now, amount = 10.5m, idTrackedItem = 1, idFood = null, idUser = 1, idIntakeType = 1 };
            _mockRepository.Setup(repo => repo.Update(intakeLog)).Throws(new Exception("Error updating intake log!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceException>(() => _service.Update(intakeLog));
        }

        [Fact]
        public void Delete_DeletesIntakeLog_WhenRepositoryDoesNotThrowException()
        {
            // Arrange
            int intakeLogId = 1;

            // Act
            _service.Delete(intakeLogId);

            // Assert
            _mockRepository.Verify(repo => repo.Delete(intakeLogId), Times.Once);
        }

        [Fact]
        public void Delete_ThrowsIntakeLogServiceDeleteException_WhenRepositoryThrowsIntakeLogDeleteException()
        {
            // Arrange
            int intakeLogId = 1;
            _mockRepository.Setup(repo => repo.Delete(intakeLogId)).Throws(new IntakeLogDeleteException("Error deleting intake log!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceDeleteException>(() => _service.Delete(intakeLogId));
        }

        [Fact]
        public void Delete_ThrowsIntakeLogServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            int intakeLogId = 1;
            _mockRepository.Setup(repo => repo.Delete(intakeLogId)).Throws(new Exception("Error deleting intake log!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceException>(() => _service.Delete(intakeLogId));
        }

        [Fact]
        public void GetAllByTrackedItem_ReturnsIntakeLogs_WhenRepositoryDoesNotThrowException()
        {
            // Arrange
            var trackedItem = new TrackedItem { /* Initialize tracked item properties */ };
            var expectedIntakeLogs = new List<IntakeLog>
            {
                new IntakeLog { id = 1, intakeTime = DateTime.Now, amount = 10.5m, idTrackedItem = trackedItem.id, idUser = 1, idIntakeType = 1 },
                new IntakeLog { id = 2, intakeTime = DateTime.Now, amount = 5.2m, idFood = 1, idUser = 2, idIntakeType = 2 },
                new IntakeLog { id = 3, intakeTime = DateTime.Now, amount = 7.8m, idTrackedItem = trackedItem.id, idUser = 1, idIntakeType = 1 }
            };

            _mockRepository.Setup(repo => repo.GetAllByTrackedItem(trackedItem, LoggedUserSingleton.Instance.User))
                           .Returns(expectedIntakeLogs);

            // Act
            var result = _service.GetAllByTrackedItem(trackedItem);

            // Assert
            Assert.Equal(expectedIntakeLogs.Count, result.Count);
            // Additional assertions based on your business logic
        }

        [Fact]
        public void GetAllByTrackedItem_ThrowsIntakeLogServiceException_WhenRepositoryThrowsIntakeLogException()
        {
            // Arrange
            var trackedItem = new TrackedItem { /* Initialize tracked item properties */ };
            _mockRepository.Setup(repo => repo.GetAllByTrackedItem(trackedItem, LoggedUserSingleton.Instance.User))
                           .Throws(new IntakeLogException("Error retrieving intake logs!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceException>(() => _service.GetAllByTrackedItem(trackedItem));
        }

        [Fact]
        public void GetAllByTrackedItem_ThrowsIntakeLogServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            var trackedItem = new TrackedItem { /* Initialize tracked item properties */ };
            _mockRepository.Setup(repo => repo.GetAllByTrackedItem(trackedItem, LoggedUserSingleton.Instance.User))
                           .Throws(new Exception("Error retrieving intake logs!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceException>(() => _service.GetAllByTrackedItem(trackedItem));
        }

        [Fact]
        public void GetAllByCurrentDateAndUserIdAndTrackedItemId_ReturnsIntakeLogs_WhenRepositoryDoesNotThrowException()
        {
            // Arrange
            var date = DateTime.Now.Date;
            var userId = 1;
            var trackedItemId = 1;
            var expectedIntakeLogs = new List<IntakeLog>
            {
                new IntakeLog { id = 1, intakeTime = DateTime.Now, amount = 10.5m, idTrackedItem = trackedItemId, idUser = userId, idIntakeType = 1 },
                new IntakeLog { id = 2, intakeTime = DateTime.Now, amount = 5.2m, idFood = 1, idUser = 2, idIntakeType = 2 },
                new IntakeLog { id = 3, intakeTime = DateTime.Now, amount = 7.8m, idTrackedItem = trackedItemId, idUser = userId, idIntakeType = 1 }
            };

            _mockRepository.Setup(repo => repo.GetAllByCurrentDateAndUserIdAndTrackedItemId(date, userId, trackedItemId))
                           .Returns(expectedIntakeLogs);

            // Act
            var result = _service.GetAllByCurrentDateAndUserIdAndTrackedItemId(date, userId, trackedItemId);

            // Assert
            Assert.Equal(expectedIntakeLogs.Count, result.Count);
            // Additional assertions based on your business logic
        }

        [Fact]
        public void GetAllByCurrentDateAndUserIdAndTrackedItemId_ThrowsIntakeLogServiceException_WhenRepositoryThrowsIntakeLogException()
        {
            // Arrange
            var date = DateTime.Now.Date;
            var userId = 1;
            var trackedItemId = 1;
            _mockRepository.Setup(repo => repo.GetAllByCurrentDateAndUserIdAndTrackedItemId(date, userId, trackedItemId))
                           .Throws(new IntakeLogException("Error retrieving intake logs!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceException>(() => _service.GetAllByCurrentDateAndUserIdAndTrackedItemId(date, userId, trackedItemId));
        }

        [Fact]
        public void GetAllByCurrentDateAndUserIdAndTrackedItemId_ThrowsIntakeLogServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            var date = DateTime.Now.Date;
            var userId = 1;
            var trackedItemId = 1;
            _mockRepository.Setup(repo => repo.GetAllByCurrentDateAndUserIdAndTrackedItemId(date, userId, trackedItemId))
                           .Throws(new Exception("Error retrieving intake logs!"));

            // Act & Assert
            Assert.Throws<IntakeLogServiceException>(() => _service.GetAllByCurrentDateAndUserIdAndTrackedItemId(date, userId, trackedItemId));
        }

        [Fact]
        public void AddRange_AddsIntakeLogs_WhenRepositoryDoesNotThrowException()
        {
            // Arrange
            var intakeLogs = new List<IntakeLog>
            {
                new IntakeLog { id = 1, intakeTime = DateTime.Now, amount = 10.5m, idTrackedItem = 1, idFood = null, idUser = 1, idIntakeType = 1 },
                new IntakeLog { id = 2, intakeTime = DateTime.Now, amount = 5.2m, idTrackedItem = null, idFood = 1, idUser = 2, idIntakeType = 2 },
                new IntakeLog { id = 3, intakeTime = DateTime.Now, amount = 7.8m, idTrackedItem = 2, idFood = null, idUser = 1, idIntakeType = 1 }
            };

            // Act
            _service.AddRange(intakeLogs);

            // Assert
            _mockRepository.Verify(repo => repo.AddRange(intakeLogs), Times.Once);
        }

        [Fact]
        public void AddRange_ThrowsIntakeLogInsertException_WhenRepositoryThrowsIntakeLogException()
        {
            // Arrange
            var intakeLogs = new List<IntakeLog>
            {
                new IntakeLog { id = 1, intakeTime = DateTime.Now, amount = 10.5m, idTrackedItem = 1, idFood = null, idUser = 1, idIntakeType = 1 }
            };
            _mockRepository.Setup(repo => repo.AddRange(intakeLogs)).Throws(new IntakeLogException("Error adding intake logs."));

            // Act & Assert
            var exception = Assert.Throws<IntakeLogInsertException>(() => _service.AddRange(intakeLogs));
            Assert.Equal("Error inserting intake logs.", exception.Message);
        }

        [Fact]
        public void AddRange_ThrowsIntakeLogInsertException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            var intakeLogs = new List<IntakeLog>
            {
                new IntakeLog { id = 1, intakeTime = DateTime.Now, amount = 10.5m, idTrackedItem = 1, idFood = null, idUser = 1, idIntakeType = 1 }
            };
            _mockRepository.Setup(repo => repo.AddRange(intakeLogs)).Throws(new Exception("General error."));

            // Act & Assert
            Assert.Throws<IntakeLogInsertException>(() => _service.AddRange(intakeLogs));
        }

    }
}
