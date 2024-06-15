using BusinessLayer.Services;
using DataLayer;
using MacrosManagerIntegrationTests.DatabaseManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerIntegrationTests.IntegrationTests
{
    public class IntakeGoalServiceTests
    {
        private readonly IntakeGoalService service = new IntakeGoalService();
        public IntakeGoalServiceTests()
        {
            IntakeGoalDatabaseManager.Instance.Clear();
            IntakeGoalDatabaseManager.Instance.AddMockData();
        }

        [Fact]
        public void GetAll_GivenMethodIsCalled_ReturnsListOfAllIntakeGoalsInDatabase()
        {
            // Arrange
            var expectedIntakeGoals = new List<IntakeGoal>()
            {
                new IntakeGoal{
                    idTrackedItem = 5,
                    idUser = 13,
                    amount = 2000,
                    intakeDate = new DateTime(2024, 01, 29),
                    endDate = new DateTime(2024, 02, 20),
                    idGoalExpectation = 3
                },
                new IntakeGoal{
                    idTrackedItem = 6,
                    idUser = 14,
                    amount = 200,
                    intakeDate = new DateTime(2024, 01, 29),
                    endDate = new DateTime(2025, 02, 20),
                    idGoalExpectation = 2
                }
            };

            DeleteAll();
            service.Add(expectedIntakeGoals[0]);
            service.Add(expectedIntakeGoals[1]);

            // Act
            List<IntakeGoal> result = service.GetAll();

            // Assert
            Assert.Equal(result.Count, expectedIntakeGoals.Count);
            Assert.Equal(expectedIntakeGoals[0].idGoalExpectation, result[0].idGoalExpectation);
            Assert.Equal(expectedIntakeGoals[0].idUser, result[0].idUser);
            Assert.Equal(expectedIntakeGoals[1].idGoalExpectation, result[1].idGoalExpectation);
            Assert.Equal(expectedIntakeGoals[1].idUser, result[1].idUser);
        }

        private void DeleteAll()
        {
            service.Delete(10);
            service.Delete(12);
            service.Delete(15);
            service.Delete(16);
            service.Delete(17);
            service.Delete(18);
            service.Delete(19);
            service.Delete(32);
            service.Delete(33);
        }

        [Fact]
        public void Add_GivenMethodIsCalled_AddsIntakeGoalToDatabase()
        {
            // Arrange
            DeleteAll();
            var newIntakeGoal = new IntakeGoal
            {
                idTrackedItem = 5,
                idUser = 13,
                amount = 2000,
                intakeDate = new DateTime(2024, 01, 29),
                endDate = new DateTime(2024, 02, 20),
                idGoalExpectation = 3
            };

            // Act
            service.Add(newIntakeGoal);

            // Assert
            var addedGoal = service.GetAll()[0];

            Assert.NotNull(addedGoal);
            Assert.Equal(newIntakeGoal.idTrackedItem, addedGoal.idTrackedItem);
            Assert.Equal(newIntakeGoal.idUser, addedGoal.idUser);
            Assert.Equal(newIntakeGoal.amount, addedGoal.amount);
            Assert.Equal(newIntakeGoal.idGoalExpectation, addedGoal.idGoalExpectation);
        }

        [Fact]
        public void Delete_GivenMethodIsCalled_DeletesIntakeGoalFromDatabase()
        {
            // Arrange
            DeleteAll();
            var newIntakeGoal = new IntakeGoal
            {
                idTrackedItem = 5,
                idUser = 13,
                amount = 2000,
                intakeDate = new DateTime(2024, 01, 29),
                endDate = new DateTime(2024, 02, 20),
                idGoalExpectation = 3
            };
            service.Add(newIntakeGoal);

            // Act
            service.Delete(service.GetAll()[0].id);

            // Assert
            var result = service.GetAll();
            Assert.Empty(result);
        }

        [Fact]
        public void GetAllByUserId_GivenMethodIsCalled_ReturnsListOfIntakeGoalsForSpecifiedUser()
        {
            // Arrange
            DeleteAll();

            var intakeGoals = new List<IntakeGoal>()
            {
                new IntakeGoal{
                    idTrackedItem = 5,
                    idUser = 13,
                    amount = 2000,
                    intakeDate = new DateTime(2024, 01, 29),
                    endDate = new DateTime(2024, 02, 20),
                    idGoalExpectation = 3
                },
                new IntakeGoal{
                    idTrackedItem = 6,
                    idUser = 14,
                    amount = 200,
                    intakeDate = new DateTime(2024, 01, 29),
                    endDate = new DateTime(2025, 02, 20),
                    idGoalExpectation = 2
                }
            };

            DeleteAll();
            service.Add(intakeGoals[0]);
            service.Add(intakeGoals[1]);

            // Act
            List<IntakeGoal> result = service.GetAllByUserId(13);

            // Assert
            Assert.Single(result);
            Assert.Equal(intakeGoals[0].idUser, result[0].idUser);
        }

        [Fact]
        public void GetAllActiveByUserId_GivenMethodIsCalled_ReturnsListOfActiveIntakeGoalsForSpecifiedUser()
        {
            // Arrange
            DeleteAll();

            var intakeGoals = new List<IntakeGoal>()
            {
                new IntakeGoal{
                    idTrackedItem = 5,
                    idUser = 13,
                    amount = 2000,
                    intakeDate = new DateTime(2024, 01, 29),
                    endDate = new DateTime(2024, 02, 20),
                    idGoalExpectation = 3
                },
                new IntakeGoal{
                    idTrackedItem = 6,
                    idUser = 13,
                    amount = 200,
                    intakeDate = new DateTime(2024, 01, 29),
                    endDate = new DateTime(2025, 02, 20),
                    idGoalExpectation = 2
                }
            };

            DeleteAll();
            service.Add(intakeGoals[0]);
            service.Add(intakeGoals[1]);

            // Act
            List<IntakeGoal> result = service.GetAllActiveByUserId(13);

            // Assert
            Assert.Single(result);
            Assert.Equal(intakeGoals[1].idTrackedItem, result[0].idTrackedItem);
        }

        [Fact]
        public void GetAllEndedByUserId_GivenMethodIsCalled_ReturnsListOfEndedIntakeGoalsForSpecifiedUser()
        {
            // Arrange
            DeleteAll();

            var intakeGoals = new List<IntakeGoal>()
            {
                new IntakeGoal{
                    idTrackedItem = 5,
                    idUser = 13,
                    amount = 2000,
                    intakeDate = new DateTime(2024, 01, 29),
                    endDate = new DateTime(2024, 02, 20),
                    idGoalExpectation = 3
                },
                new IntakeGoal{
                    idTrackedItem = 6,
                    idUser = 13,
                    amount = 200,
                    intakeDate = new DateTime(2024, 01, 29),
                    endDate = new DateTime(2025, 02, 20),
                    idGoalExpectation = 2
                }
            };

            DeleteAll();
            service.Add(intakeGoals[0]);
            service.Add(intakeGoals[1]);

            // Act
            List<IntakeGoal> result = service.GetAllEndedByUserId(13);

            // Assert
            Assert.Single(result);
            Assert.Equal(intakeGoals[0].idTrackedItem, result[0].idTrackedItem);
        }

        [Fact]
        public void Update_GivenMethodIsCalled_UpdatesIntakeGoalInDatabase()
        {
            // Arrange
            DeleteAll();
            var intakeGoal = new IntakeGoal
            {
                idTrackedItem = 5,
                idUser = 13,
                amount = 2000,
                intakeDate = new DateTime(2024, 01, 29),
                endDate = new DateTime(2024, 02, 20),
                idGoalExpectation = 3
            };
            service.Add(intakeGoal);

            var intakeGoalUpdated = service.GetAll()[0];
            intakeGoalUpdated.amount = 80;

            // Act
            service.Update(intakeGoalUpdated);
            var result = service.GetAll();

            // Assert
            Assert.Single(result);
            Assert.Equal(intakeGoalUpdated.amount, result[0].amount);
        }
    }
}
