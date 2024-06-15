using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using MacrosManagerIntegrationTests.DatabaseManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerIntegrationTests.IntegrationTests {
    public class NutrientFoodAssociationTests {

        public NutrientFoodAssociationTests() {
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void GetAll_WhenCalled_ReturnsAllNutrientFoodAssociations() {
            // Arrange
            NutrientFoodAssociationDatabaseManager.Instance.AddMockData();
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();
            // Act
            var result = nutrientFoodAssociationService.GetAll().Where<NutrientFoodAssociation>(nutrientFoodAssociation => nutrientFoodAssociation.amount > 100000).ToList<NutrientFoodAssociation>(); ;

            // Assert
            Assert.Equal(5, result.Count);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void Add_WhenCalledWithValidData_AddsNutrientFoodAssociation() {
            // Arrange
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();
            var newAssociation = new NutrientFoodAssociation {
                idTrackedItem = 7,
                idFood = 10,
                amount = 100010
            };

            // Act
            nutrientFoodAssociationService.Add(newAssociation);

            // Assert
            var result = nutrientFoodAssociationService.GetAll().FirstOrDefault(a => a.idTrackedItem == 7 && a.idFood == 10);
            Assert.Equal(newAssociation.amount, result.amount);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void Add_WhenCalledWithExistingData_ThrowsNutrientFoodAssociationServiceInsertException() {
            // Arrange
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();
            var existingAssociation = new NutrientFoodAssociation {
                idTrackedItem = 2,
                idFood = 1,
                amount = 100001
            };

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceInsertException>(() => nutrientFoodAssociationService.Add(existingAssociation));
            Assert.Equal("Error adding nutrient-food association.", exception.Message);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }

    }
}
