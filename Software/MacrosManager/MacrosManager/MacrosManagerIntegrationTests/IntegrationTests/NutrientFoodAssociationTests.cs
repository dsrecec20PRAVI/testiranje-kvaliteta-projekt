using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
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

        [Fact]
        public void Update_WhenCalledWithValidData_UpdatesNutrientFoodAssociation() {
            // Arrange
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();
            var associationToUpdate = new NutrientFoodAssociation {
                idTrackedItem = 4,
                idFood = 7,
                amount = 100777 // Initial amount
            };

            nutrientFoodAssociationService.Add(associationToUpdate);

            // Modify the amount
            associationToUpdate.amount = 200000;

            // Act
            nutrientFoodAssociationService.Update(associationToUpdate);

            // Assert
            var updatedAssociation = nutrientFoodAssociationService.GetAll().FirstOrDefault(a => a.idTrackedItem == 4 && a.idFood == 7);
            Assert.NotNull(updatedAssociation);
            Assert.Equal(200000, updatedAssociation.amount);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void Update_WhenCalledWithNonExistingData_ThrowsNutrientFoodAssociationServiceUpdateException() {
            // Arrange
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();
            var nonExistingAssociation = new NutrientFoodAssociation {
                idTrackedItem = 999,
                idFood = 999,
                amount = 100001
            };

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceUpdateException>(() => nutrientFoodAssociationService.Update(nonExistingAssociation));
            Assert.Equal("Error updating nutrient-food association.", exception.Message);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void Update_WhenCalledWithInvalidData_ThrowsNutrientFoodAssociationServiceException() {
            // Arrange
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();
            NutrientFoodAssociation invalidAssociation = null; // Invalid data

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceUpdateException>(() => nutrientFoodAssociationService.Update(invalidAssociation));
            Assert.Equal("Error updating nutrient-food association.", exception.Message);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void Delete_WhenCalledWithValidId_DeletesNutrientFoodAssociation() {
            // Arrange
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();
            var associationToDelete = new NutrientFoodAssociation {
                idTrackedItem = 4,
                idFood = 7,
                amount = 100001
            };

            nutrientFoodAssociationService.Add(associationToDelete);

            // Act
            nutrientFoodAssociationService.Delete(associationToDelete.idFood);

            // Assert
            var deletedAssociation = nutrientFoodAssociationService.GetAll().FirstOrDefault(a => a.idTrackedItem == 4 && a.idFood == 7);
            Assert.Null(deletedAssociation);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void Delete_WhenCalledWithNonExistingId_ThrowsNutrientFoodAssociationServiceDeleteException() {
            // Arrange
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();
            int nonExistingId = 999;

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceDeleteException>(() => nutrientFoodAssociationService.Delete(nonExistingId));
            Assert.Equal("Error deleting nutrient-food association.", exception.Message);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void AddRange_WhenCalledWithValidData_AddsNutrientFoodAssociations() {
            // Arrange
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();
            var newAssociations = new List<NutrientFoodAssociation> {
                new NutrientFoodAssociation { idTrackedItem = 4, idFood = 11, amount = 100011 },
                new NutrientFoodAssociation { idTrackedItem = 4, idFood = 12, amount = 100012 },
                new NutrientFoodAssociation { idTrackedItem = 4, idFood = 13, amount = 100013 }
            };

            // Act
            nutrientFoodAssociationService.AddRange(newAssociations);

            // Assert
            var result = nutrientFoodAssociationService.GetAll()
                .Where(a => newAssociations.Any(na => na.idTrackedItem == a.idTrackedItem && na.idFood == a.idFood))
                .ToList();
            Assert.Equal(newAssociations.Count, result.Count);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void AddRange_WhenCalledWithSomeExistingData_ThrowsNutrientFoodAssociationServiceInsertException() {
            // Arrange
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();
            var newAssociations = new List<NutrientFoodAssociation> {
                new NutrientFoodAssociation { idTrackedItem = 2, idFood = 1, amount = 100001 }, // Existing data
                new NutrientFoodAssociation { idTrackedItem = 8, idFood = 11, amount = 100011 },
                new NutrientFoodAssociation { idTrackedItem = 9, idFood = 12, amount = 100012 }
            };

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceInsertException>(() => nutrientFoodAssociationService.AddRange(newAssociations));
            Assert.Equal("Error adding nutrient-food associations.", exception.Message);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }

        [Fact]
        public void AddRange_WhenCalledWithInvalidData_ThrowsNutrientFoodAssociationServiceException() {
            // Arrange
            var nutrientFoodAssociationService = new NutrientFoodAssociationService();
            List<NutrientFoodAssociation> invalidAssociations = null; // Invalid data

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceInsertException>(() => nutrientFoodAssociationService.AddRange(invalidAssociations));
            Assert.Equal("Error adding nutrient-food associations.", exception.Message);

            // Clean up
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }
    }
}
