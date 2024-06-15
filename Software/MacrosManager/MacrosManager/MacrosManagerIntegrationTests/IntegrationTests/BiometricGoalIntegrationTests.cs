using BusinessLayer.Services;
using DataLayer;
using MacrosManagerIntegrationTests.DatabaseManagers.MacrosManagerIntegrationTests.DatabaseManagers;
using ScottPlot.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Xunit;

namespace MacrosManagerIntegrationTests.IntegrationTests
{
    public class BiometricGoalIntegrationTests
    {
        private readonly BiometricsGoalService service = new BiometricsGoalService();
        public BiometricGoalIntegrationTests()
        {
            BiometricsGoalDatabaseManager.Instance.Clear();
            BiometricsGoalDatabaseManager.Instance.AddMockData();
        }

        [Fact]
        public void GetAll_GivenMethodIsCalled_ReturnsListOfAllBiometricsGoalsInDatabase()
        {
            // Arrange
            var expectedBiometricsGoals = new List<BiometricsGoal>()
            {
                new BiometricsGoal{
                    idGoal = 2,
                    idUser = 13,
                    idBiometrics = 1,
                    isActive = false,
                    endAmount = 80,
                    completionDate = new DateTime(2024, 07, 01),
                    startingnDate = new DateTime(2024, 01, 29)
                },
                new BiometricsGoal{
                    idGoal = 3,
                    idUser = 14,
                    idBiometrics = 1,
                    isActive = false,
                    endAmount = 80,
                    completionDate = new DateTime(2024, 07, 01),
                    startingnDate = new DateTime(2024, 01, 29)
                }
            };

            DeleteAll();
            service.Add(expectedBiometricsGoals[0]);
            service.Add(expectedBiometricsGoals[1]);

            // Act
            List<BiometricsGoal> result = service.GetAll();

            // Assert
            Assert.Equal(result.Count, expectedBiometricsGoals.Count);
            Assert.Equal(expectedBiometricsGoals[0].idGoal, result[0].idGoal);
            Assert.Equal(expectedBiometricsGoals[0].idUser, result[0].idUser);
            Assert.Equal(expectedBiometricsGoals[1].idGoal, result[1].idGoal);
            Assert.Equal(expectedBiometricsGoals[1].idUser, result[1].idUser);
        }

        private void DeleteAll()
        {
            service.Delete(7);
            service.Delete(8);
            service.Delete(11);
            service.Delete(12);
            service.Delete(13);
            service.Delete(14);
        }

        [Fact]
        public void Add_GivenMethodIsCalled_AddsBiometricsGoalToDatabase()
        {
            // Arrange
            var newBiometricsGoal = new BiometricsGoal
            {
                idGoal = 2,
                idUser = 13,
                idBiometrics = 1,
                isActive = false,
                endAmount = 80,
                completionDate = new DateTime(2024, 07, 01),
                startingnDate = new DateTime(2024, 01, 29)
            };

            // Act
            service.Add(newBiometricsGoal);

            // Assert
            var addedGoal = service.GetAll()[6];

            Assert.NotNull(addedGoal);
            Assert.Equal(newBiometricsGoal.idGoal, addedGoal.idGoal);
            Assert.Equal(newBiometricsGoal.idUser, addedGoal.idUser);
            Assert.Equal(newBiometricsGoal.idBiometrics, addedGoal.idBiometrics);
            Assert.Equal(newBiometricsGoal.endAmount, addedGoal.endAmount);
            Assert.Equal(newBiometricsGoal.isActive, addedGoal.isActive);   
            Assert.Equal(newBiometricsGoal.completionDate, addedGoal.completionDate);
            Assert.Equal(newBiometricsGoal.startingnDate, addedGoal.startingnDate);
        }

        [Fact]
        public void Delete_GivenMethodIsCalled_DeletesBiometricsGoalFromDatabase()
        {
            // Arrange
            var biometricsGoalToDelete = new BiometricsGoal
            {
                id = 7,
                idGoal = 2,
                idUser = 13,
                idBiometrics = 1,
                isActive = false,
                endAmount = 80,
                completionDate = new DateTime(2024, 07, 01),
                startingnDate = new DateTime(2024, 01, 29)
            };

            // Act
            service.Add(biometricsGoalToDelete);
            service.Delete(biometricsGoalToDelete.id);

            // Assert
            var allBiometricsGoals = service.GetAll();
            Assert.DoesNotContain(biometricsGoalToDelete, allBiometricsGoals);
        }

        [Fact]
        public void GetAllByUserId_GivenMethodIsCalled_ReturnsListOfBiometricsGoalsForSpecifiedUser()
        {
            // Arrange
            DeleteAll();

            var newBiometricsGoals = new List<BiometricsGoal>()
            {
                new BiometricsGoal{
                    idGoal = 2,
                    idUser = 13,
                    idBiometrics = 1,
                    isActive = false,
                    endAmount = 80,
                    completionDate = new DateTime(2024, 07, 01),
                    startingnDate = new DateTime(2024, 01, 29)
                },
                new BiometricsGoal{
                    idGoal = 3,
                    idUser = 14,
                    idBiometrics = 1,
                    isActive = false,
                    endAmount = 80,
                    completionDate = new DateTime(2024, 07, 01),
                    startingnDate = new DateTime(2024, 01, 29)
                }
            };
            service.Add(newBiometricsGoals[0]);
            service.Add(newBiometricsGoals[1]);

            // Act
            List<BiometricsGoal> result = service.GetAllByUserId(13);

            // Assert
            Assert.Single(result);
            Assert.Equal(newBiometricsGoals[0].idUser, result[0].idUser);
        }

        [Fact]
        public void GetAllActiveByUserId_GivenMethodIsCalled_ReturnsListOfActiveBiometricsGoalsForSpecifiedUser()
        {
            // Arrange
            DeleteAll();
            var newBiometricsGoals = new List<BiometricsGoal>()
            {
                new BiometricsGoal{
                    idGoal = 2,
                    idUser = 13,
                    idBiometrics = 1,
                    isActive = false,
                    endAmount = 80,
                    completionDate = new DateTime(2024, 02, 29),
                    startingnDate = new DateTime(2024, 01, 29)
                },
                new BiometricsGoal{
                    idGoal = 3,
                    idUser = 13,
                    idBiometrics = 2,
                    isActive = false,
                    endAmount = 80,
                    completionDate = new DateTime(2025, 07, 01),
                    startingnDate = new DateTime(2024, 01, 29)
                }
            };
            service.Add(newBiometricsGoals[0]);
            service.Add(newBiometricsGoals[1]);

            // Act
            List<BiometricsGoal> result = service.GetAllActiveByUserId(13);

            // Assert
            Assert.Single(result);
            Assert.Equal(newBiometricsGoals[1].idBiometrics, result[0].idBiometrics);
        }

        [Fact]
        public void GetAllEndedByUserId_GivenMethodIsCalled_ReturnsListOfEndedBiometricsGoalsForSpecifiedUser()
        {
            // Arrange
            DeleteAll();
            var newBiometricsGoals = new List<BiometricsGoal>()
            {
                new BiometricsGoal{
                    idGoal = 2,
                    idUser = 13,
                    idBiometrics = 1,
                    isActive = false,
                    endAmount = 80,
                    completionDate = new DateTime(2024, 02, 29),
                    startingnDate = new DateTime(2024, 01, 29)
                },
                new BiometricsGoal{
                    idGoal = 3,
                    idUser = 13,
                    idBiometrics = 2,
                    isActive = false,
                    endAmount = 80,
                    completionDate = new DateTime(2025, 07, 01),
                    startingnDate = new DateTime(2024, 01, 29)
                }
            };
            service.Add(newBiometricsGoals[0]);
            service.Add(newBiometricsGoals[1]);

            // Act
            List<BiometricsGoal> result = service.GetAllEndedByUserId(13);

            // Assert
            Assert.Single(result);
            Assert.Equal(newBiometricsGoals[0].idBiometrics, result[0].idBiometrics);
        }

        [Fact]
        public void Update_GivenMethodIsCalled_UpdatesBiometricsGoalInDatabase()
        {
            // Arrange
            DeleteAll();
            var biometricsGoal = new BiometricsGoal
            {
                id = 7,
                idGoal = 2,
                idUser = 13,
                idBiometrics = 1,
                isActive = false,
                endAmount = 90,
                completionDate = new DateTime(2024, 07, 01),
                startingnDate = new DateTime(2024, 01, 29)
            };
            service.Add(biometricsGoal);

            var biometricsGoalUpdated = service.GetAll()[0];
            biometricsGoalUpdated.endAmount = 80;

            // Act
            service.Update(biometricsGoalUpdated);
            var result = service.GetAll();

            // Assert
            Assert.Single(result);
            Assert.Equal(biometricsGoalUpdated.endAmount, result[0].endAmount);
        }
    }
}
