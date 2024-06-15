using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using EntityLayer.Singletons;
using MacrosManagerIntegrationTests.DatabaseManagers;
using Moq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerIntegrationTests.IntegrationTests {
    public class IntakeLogServiceTests {
        public IntakeLogServiceTests() {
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
        public void AddRange_WhenCalled_AddsAllIntakeLogs() {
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

        [Fact]
        public void AddRange_ThrowsIntakeLogInsertException_WhenIdAlreadyExists() {
            // Arrange
            var intakeLogService = new IntakeLogService();
            var existingIntakeLog = intakeLogService.GetAll();

            var intakeLogs = new List<IntakeLog>
            {
                new IntakeLog { id = existingIntakeLog[0].id, intakeTime = new DateTime(2024, 1, 3, 9, 0, 0), amount = 100, idTrackedItem = 3, idFood = 2, idUser = 14, idIntakeType = 1 },
                new IntakeLog { id = existingIntakeLog[1].id, intakeTime = new DateTime(2024, 1, 3, 10, 0, 0), amount = 200, idTrackedItem = 4, idFood = 3, idUser = 15, idIntakeType = 2 }
            };

            // Act & Assert
            var ex = Assert.Throws<IntakeLogInsertException>(() => intakeLogService.AddRange(intakeLogs));
            Assert.Equal("Error inserting intake logs.", ex.Message);
        }


        [Fact]
        public void GetAllIntakeLogs_WhenCalled_ReturnsAllIntakeLogs() {
            // Arrange
            var intakeLogService = new IntakeLogService();

            // Act
            List<IntakeLog> result = intakeLogService.GetAllIntakeLogs();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void Add_WhenCalled_AddsIntakeLog() {
            // Arrange
            var intakeLogService = new IntakeLogService();
            var newIntakeLog = new IntakeLog {
                intakeTime = new DateTime(2024, 1, 3, 8, 0, 0),
                amount = 150,
                idTrackedItem = 2,
                idFood = 1,
                idUser = 13,
                idIntakeType = 1
            };

            // Act
            intakeLogService.Add(newIntakeLog);

            // Assert
            var result = intakeLogService.GetAllIntakeLogs();
            Assert.NotNull(result);
            Assert.Contains(result, log => log.amount == 150 && log.idUser == 13 && log.idTrackedItem == 2 && log.idFood == 1);
        }

        [Fact]
        public void Add_ThrowsIntakeLogServiceInsertException_WhenIdAlreadyExists() {
            // Arrange
            var intakeLogService = new IntakeLogService();
            var existingIntakeLog = new IntakeLog {
                id = 118, // Assuming 118 already exists in the database
                intakeTime = new DateTime(2024, 1, 3, 8, 0, 0),
                amount = 150,
                idTrackedItem = 2,
                idFood = 1,
                idUser = 13,
                idIntakeType = 1
            };
            intakeLogService.Add(existingIntakeLog); // Pre-add the existing log to simulate the conflict

            var newIntakeLog = new IntakeLog {
                id = 118, // Conflict ID
                intakeTime = new DateTime(2024, 1, 3, 9, 0, 0),
                amount = 100,
                idTrackedItem = 3,
                idFood = 2,
                idUser = 14,
                idIntakeType = 1
            };

            // Act & Assert
            var ex = Assert.Throws<IntakeLogServiceInsertException>(() => intakeLogService.Add(newIntakeLog));
            Assert.Equal("Error adding intake log.", ex.Message);
        }

        [Fact]
        public void Update_WhenCalled_UpdatesIntakeLog() {
            // Arrange
            var intakeLogService = new IntakeLogService();
            var originalIntakeLog = new IntakeLog {
                intakeTime = new DateTime(2024, 1, 3, 8, 0, 0),
                amount = 150,
                idTrackedItem = 2,
                idFood = 1,
                idUser = 13,
                idIntakeType = 1
            };
            intakeLogService.Add(originalIntakeLog);

            var updatedIntakeLog = originalIntakeLog;
            updatedIntakeLog.idIntakeType = 2;

            // Act
            intakeLogService.Update(updatedIntakeLog);

            // Assert
            var result = intakeLogService.GetAllIntakeLogs().FirstOrDefault(log => log.id == originalIntakeLog.id);
            Assert.NotNull(result);
            Assert.NotEqual(1, result.idIntakeType);
            
        }

        [Fact]
        public void Update_ThrowsIntakeLogServiceUpdateException_WhenLogDoesNotExist() {
            // Arrange
            var intakeLogService = new IntakeLogService();
            var nonExistentIntakeLog = new IntakeLog {
                id = 999, // Assuming this ID does not exist
                intakeTime = new DateTime(2024, 1, 3, 9, 0, 0),
                amount = 200,
                idTrackedItem = 3,
                idFood = 2,
                idUser = 13,
                idIntakeType = 1
            };

            // Act & Assert
            var ex = Assert.Throws<IntakeLogServiceUpdateException>(() => intakeLogService.Update(nonExistentIntakeLog));
            Assert.Equal("Error updating intake log.", ex.Message);
        }

        [Fact]
        public void Delete_WhenCalled_DeletesIntakeLog() {
            // Arrange
            var intakeLogService = new IntakeLogService();
            var intakeLog = new IntakeLog {
                intakeTime = new DateTime(2024, 1, 3, 8, 0, 0),
                amount = 150,
                idTrackedItem = 2,
                idFood = 1,
                idUser = 13,
                idIntakeType = 1
            };
            intakeLogService.Add(intakeLog);

            // Act
            intakeLogService.Delete(intakeLog.id);

            // Assert
            var result = intakeLogService.GetAllIntakeLogs();
            Assert.DoesNotContain(result, log => log.id == intakeLog.id);
        }

        [Fact]
        public void Delete_ThrowsIntakeLogServiceDeleteException_WhenLogDoesNotExist() {
            // Arrange
            var intakeLogService = new IntakeLogService();
            var nonExistentId = 999; // Assuming this ID does not exist

            // Act & Assert
            var ex = Assert.Throws<IntakeLogServiceDeleteException>(() => intakeLogService.Delete(nonExistentId));
            Assert.Equal("Error deleting intake log.", ex.Message);
        }

        [Fact]
        public void GetAllByTrackedItem_WhenCalled_ReturnsAllIntakeLogsForTrackedItem() {
            // Arrange
            var intakeLogService = new IntakeLogService();
            var tracketItemService = new TrackedItemService();
            var userService = new UserService();
            var trackedItem = tracketItemService.GetAll().First<TrackedItem>();
            var loggedUser = userService.GetAll().First<User>();
            var intakeLogs = new List<IntakeLog>
            {
                new IntakeLog { intakeTime = new DateTime(2024, 1, 3, 8, 0, 0), amount = 150, idTrackedItem = trackedItem.id, idUser = loggedUser.id, idIntakeType = 1 },
                new IntakeLog { intakeTime = new DateTime(2024, 1, 3, 12, 0, 0), amount = 200, idTrackedItem = trackedItem.id, idUser = loggedUser.id, idIntakeType = 2 }
            };

            foreach (var log in intakeLogs) {
                intakeLogService.Add(log);
            }

            // Act
            var result = intakeLogService.GetAllByTrackedItem(trackedItem);

            // Assert
            Assert.NotNull(result);
            Assert.All(result, log => Assert.Equal(trackedItem.id, log.idTrackedItem));
            Assert.All(result, log => Assert.Equal(loggedUser.id, log.idUser));
        }

        [Fact]
        public void GetAllByCurrentDateAndUserIdAndTrackedItemId_WhenCalled_ReturnsAllIntakeLogsForSpecifiedDateUserAndTrackedItem() {
            // Arrange
            var intakeLogService = new IntakeLogService();
            var userService = new UserService();
            var loggedUser = userService.GetAll().First<User>();
            var date = new DateTime(2024, 1, 3);
            var trackedItemId = 2;
            var intakeLogs = new List<IntakeLog>
            {
                new IntakeLog { intakeTime = new DateTime(2024, 1, 3, 8, 0, 0), amount = 150, idTrackedItem = 2, idUser = loggedUser.id, idIntakeType = 1 },
                new IntakeLog { intakeTime = new DateTime(2024, 1, 3, 12, 0, 0), amount = 200, idTrackedItem = 2, idUser = loggedUser.id, idIntakeType = 2 },
                new IntakeLog { intakeTime = new DateTime(2024, 1, 4, 8, 0, 0), amount = 150, idTrackedItem = 2, idUser = loggedUser.id, idIntakeType = 1 }, // Different date
                new IntakeLog { intakeTime = new DateTime(2024, 1, 3, 8, 0, 0), amount = 150, idTrackedItem = 2, idUser = loggedUser.id, idIntakeType = 1 } // Different tracked item
            };

            foreach (var log in intakeLogs) {
                intakeLogService.Add(log);
            }

            // Act
            var result = intakeLogService.GetAllByCurrentDateAndUserIdAndTrackedItemId(date, loggedUser.id, trackedItemId);

            // Assert
            Assert.NotNull(result);
            Assert.All(result, log => Assert.Equal(trackedItemId, log.idTrackedItem));
            Assert.All(result, log => Assert.Equal(loggedUser.id, log.idUser));
            Assert.All(result, log => Assert.Equal(date.Date, log.intakeTime.Date));
        }
    }
}
