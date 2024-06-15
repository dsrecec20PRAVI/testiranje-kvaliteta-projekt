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
            NutrientFoodAssociationDatabaseManager.Instance.AddMockData();
        }

        [Fact]
        public void GetAll_WhenCalled_ReturnsAllNutrientFoodAssociations() {
            // Arrange
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();

            // Act
            var result = nutrientFoodAssociationService.GetAll().Where<NutrientFoodAssociation>(nutrientFoodAssociation => nutrientFoodAssociation.amount > 100000).ToList<NutrientFoodAssociation>(); ;

            // Assert
            Assert.Equal(5, result.Count);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }
    }
}
