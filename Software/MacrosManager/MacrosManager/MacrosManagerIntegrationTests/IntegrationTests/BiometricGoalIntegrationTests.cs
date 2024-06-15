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
            List<BiometricsGoal> expectedBiometricsGoals = new List<BiometricsGoal>()
                {
                    new BiometricsGoal { id = 7, idGoal = 2, idUser = 13, idBiometrics = 1, isActive = false, endAmount = 80, completionDate = new DateTime(2024, 07, 01), startingnDate = new DateTime(2024, 01, 29) },
                    new BiometricsGoal { id = 8, idGoal = 2, idUser = 13, idBiometrics = 5, isActive = false, endAmount = 80, completionDate = new DateTime(2024, 07, 01), startingnDate = new DateTime(2024, 01, 29) },
                    new BiometricsGoal { id = 11, idGoal = 2, idUser = 13, idBiometrics = 6, isActive = false, endAmount = 10, completionDate = new DateTime(2024, 05, 23), startingnDate = new DateTime(2024, 01, 30) },
                    new BiometricsGoal { id = 12, idGoal = 2, idUser = 20, idBiometrics = 5, isActive = false, endAmount = 50, completionDate = new DateTime(2025, 12, 25), startingnDate = new DateTime(2024, 04, 12) },
                    new BiometricsGoal { id = 13, idGoal = 1, idUser = 21, idBiometrics = 1, isActive = false, endAmount = 88, completionDate = new DateTime(2024, 05, 12), startingnDate = new DateTime(2024, 04, 12) },
                    new BiometricsGoal { id = 14, idGoal = 2, idUser = 26, idBiometrics = 5, isActive = false, endAmount = 40, completionDate = new DateTime(2025, 12, 25), startingnDate = new DateTime(2024, 04, 16) }
                };

            // Act
            List<BiometricsGoal> result = service.GetAll();

            // Assert
            Assert.Equal(expectedBiometricsGoals.ToString(), result.ToString());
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
            var allBiometricsGoals = service.GetAll();
            Assert.Equal(newBiometricsGoal.idGoal, allBiometricsGoals[6].idGoal);
            Assert.Equal(newBiometricsGoal.idUser, allBiometricsGoals[6].idUser);
            Assert.Equal(newBiometricsGoal.idBiometrics, allBiometricsGoals[6].idBiometrics);
            Assert.Equal(newBiometricsGoal.endAmount, allBiometricsGoals[6].endAmount);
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
    }
}
