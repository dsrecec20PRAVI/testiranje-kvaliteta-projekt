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
    public class BiometricsServiceIntegrationTests
    {
        readonly BiometricService biometricService = new BiometricService();
        public BiometricsServiceIntegrationTests()
        {
            BiometricsDatabaseManager.Clear();
            BiometricsDatabaseManager.AddMockData();
        }

        [Fact]
        public void GetAll_GivenMethodIsCalled_ReturnsListOfAllBiometricsInDatabase()
        {
            // Arrange
            List<Biometric> expectedBiometrics = new List<Biometric>
            {
                new Biometric { id = 1, name = "Weight", color = "B391DF", description = null, idMeasuringUnit = 2 },
                new Biometric { id = 2, name = "Height", color = "266DC1", description = null, idMeasuringUnit = 3 },
                new Biometric { id = 3, name = "Waist circumference", color = "C24DBE", description = null, idMeasuringUnit = 1 },
                new Biometric { id = 4, name = "Biceps circumference", color = "13219F", description = null, idMeasuringUnit = 3 },
                new Biometric { id = 5, name = "Bench press", color = "D37B3A", description = null, idMeasuringUnit = 2 },
                new Biometric { id = 6, name = "Pull ups", color = "E5C552", description = null, idMeasuringUnit = 7 }
            };

            //Act
            List<Biometric> result = biometricService.GetAll();

            //Assert
            Assert.Equal(expectedBiometrics.ToString(), result.ToString());
        }
    }
}
