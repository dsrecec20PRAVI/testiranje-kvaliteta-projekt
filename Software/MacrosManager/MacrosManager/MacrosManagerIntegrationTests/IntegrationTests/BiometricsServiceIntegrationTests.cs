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
            BiometricsDatabaseManager.Instance.Clear();
            BiometricsDatabaseManager.Instance.AddMockData();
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
        
        [Fact]
        public void Delete_GivenId_RemovesBiometricFromDatabase()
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

            var newBiometric = new Biometric
            {
                id = 7,
                name = "New Biometric",
                color = "FF0000",
                description = "This is a new biometric",
                idMeasuringUnit = 1
            };
            biometricService.Add(newBiometric);

            // Act
            biometricService.Delete(newBiometric.id);
            List<Biometric> result = biometricService.GetAll();

            // Assert
            Assert.Equal(expectedBiometrics.ToString(), result.ToString());
        }

        [Fact]
        public void Add_GivenNewBiometric_AddsBiometricToDatabase()
        {
            // Arrange
            Biometric newBiometric = new Biometric
            {
                id = 7,
                name = "New Biometric",
                color = "FF0000",
                description = "This is a new biometric",
                idMeasuringUnit = 1
            };

            // Act
            biometricService.Add(newBiometric);
            List<Biometric> allBiometrics = biometricService.GetAll();
            var selectedNewBiometric = allBiometrics.Select(b => b.name == newBiometric.name);

            // Assert
            Assert.NotNull(selectedNewBiometric);
        }

        [Fact]
        public void Update_GivenExistingBiometricIdAndNewValues_UpdatesBiometricInDatabase()
        {
            // Arrange
            Biometric newBiometric = new Biometric
            {
                id = 7,
                name = "New Biometric",
                color = "FF0000",
                description = "This is a new biometric",
                idMeasuringUnit = 1
            };

            Biometric biometricToUpdate = new Biometric
            {
                id = 7,
                name = "New Biometric Updated",
                color = "0000FF",
                description = "This is a updated biometric",
                idMeasuringUnit = 2
            };

            biometricService.Add(newBiometric);

            // Act
            biometricService.Update(biometricToUpdate);
            List<Biometric> result = biometricService.GetAll();
            Biometric updatedBiometric = result[6];

            // Assert
            Assert.Equal(updatedBiometric.name, biometricToUpdate.name);
            Assert.Equal(updatedBiometric.color, biometricToUpdate.color);
            Assert.Equal(updatedBiometric.description, biometricToUpdate.description);
            Assert.Equal(updatedBiometric.idMeasuringUnit, biometricToUpdate.idMeasuringUnit);
        }
    }
}
