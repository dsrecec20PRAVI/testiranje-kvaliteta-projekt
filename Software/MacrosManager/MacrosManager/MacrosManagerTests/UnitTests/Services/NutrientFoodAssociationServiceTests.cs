using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer.Exceptions;
using DataLayer;
using DataLayer.Repositories;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests.Services
{
    public class NutrientFoodAssociationServiceTests
    {
        private readonly Mock<INutrientFoodAssociationRepository> _mockRepository;
        private readonly NutrientFoodAssociationService _service;

        public NutrientFoodAssociationServiceTests()
        {
            _mockRepository = new Mock<INutrientFoodAssociationRepository>();
            _service = new NutrientFoodAssociationService(_mockRepository.Object);
        }

        [Fact]
        public void Constructor_WithoutArguments_InitializesRepository()
        {
            // Act
            var service = new NutrientFoodAssociationService();

            // Assert
            Assert.NotNull(service);
        }

        [Fact]
        public void GetAll_ReturnsAllNutrientFoodAssociations_WhenRepositoryReturnsData()
        {
            // Arrange
            var nutrientFoodAssociations = new List<NutrientFoodAssociation>
            {
                new NutrientFoodAssociation { idFood = 1, idTrackedItem = 1, amount = 10.5m },
                new NutrientFoodAssociation { idFood = 2, idTrackedItem = 2, amount = 5.2m },
                new NutrientFoodAssociation { idFood = 3, idTrackedItem = 3, amount = 7.8m }
            };
            _mockRepository.Setup(repo => repo.GetAll()).Returns(nutrientFoodAssociations);

            // Act
            var result = _service.GetAll();

            // Assert
            Assert.Equal(nutrientFoodAssociations.Count, result.Count);
            // Additional assertions can be made to check if the returned list matches the expected data.
        }

        [Fact]
        public void GetAll_ThrowsNutrientFoodAssociationServiceRetrieveException_WhenRepositoryThrowsNutrientFoodAssociationException()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetAll()).Throws(new NutrientFoodAssociationException("Error fetching nutrient-food associations."));

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceRetrieveException>(() => _service.GetAll());
            Assert.Equal("Error retrieving nutrient-food associations.", exception.Message);
        }

        [Fact]
        public void GetAll_ThrowsNutrientFoodAssociationServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetAll()).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceException>(() => _service.GetAll());
            Assert.Equal("An unexpected error occurred in NutrientFoodAssociationService.", exception.Message);
        }

        [Fact]
        public void Add_CallsRepositoryAddOnce()
        {
            // Arrange
            var newAssociation = new NutrientFoodAssociation { idFood = 1, idTrackedItem = 1, amount = 10.5m };

            // Act
            _service.Add(newAssociation);

            // Assert
            _mockRepository.Verify(repo => repo.Add(newAssociation), Times.Once);
        }

        [Fact]
        public void Add_ThrowsNutrientFoodAssociationServiceInsertException_WhenRepositoryThrowsNutrientFoodAssociationInsertException()
        {
            // Arrange
            var newAssociation = new NutrientFoodAssociation { idFood = 1, idTrackedItem = 1, amount = 10.5m };
            _mockRepository.Setup(repo => repo.Add(newAssociation)).Throws(new NutrientFoodAssociationInsertException(""));

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceInsertException>(() => _service.Add(newAssociation));
            Assert.Equal("Error adding nutrient-food association.", exception.Message);
        }

        [Fact]
        public void Add_ThrowsNutrientFoodAssociationServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            var newAssociation = new NutrientFoodAssociation { idFood = 1, idTrackedItem = 1, amount = 10.5m };
            _mockRepository.Setup(repo => repo.Add(newAssociation)).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceException>(() => _service.Add(newAssociation));
            Assert.Equal("An unexpected error occurred in NutrientFoodAssociationService.", exception.Message);
        }

        [Fact]
        public void Update_CallsRepositoryUpdateOnce()
        {
            // Arrange
            var associationToUpdate = new NutrientFoodAssociation { idFood = 1, idTrackedItem = 1, amount = 10.5m };

            // Act
            _service.Update(associationToUpdate);

            // Assert
            _mockRepository.Verify(repo => repo.Update(associationToUpdate), Times.Once);
        }

        [Fact]
        public void Update_ThrowsNutrientFoodAssociationServiceUpdateException_WhenRepositoryThrowsNutrientFoodAssociationUpdateException()
        {
            // Arrange
            var associationToUpdate = new NutrientFoodAssociation { idFood = 1, idTrackedItem = 1, amount = 10.5m };
            _mockRepository.Setup(repo => repo.Update(associationToUpdate)).Throws(new NutrientFoodAssociationUpdateException(""));

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceUpdateException>(() => _service.Update(associationToUpdate));
            Assert.Equal("Error updating nutrient-food association.", exception.Message);
        }

        [Fact]
        public void Update_ThrowsNutrientFoodAssociationServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            var associationToUpdate = new NutrientFoodAssociation { idFood = 1, idTrackedItem = 1, amount = 10.5m };
            _mockRepository.Setup(repo => repo.Update(associationToUpdate)).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceException>(() => _service.Update(associationToUpdate));
            Assert.Equal("An unexpected error occurred in NutrientFoodAssociationService.", exception.Message);
        }

        [Fact]
        public void Delete_CallsRepositoryDeleteOnce()
        {
            // Arrange
            int associationId = 1;

            // Act
            _service.Delete(associationId);

            // Assert
            _mockRepository.Verify(repo => repo.Delete(associationId), Times.Once);
        }

        [Fact]
        public void Delete_ThrowsNutrientFoodAssociationServiceDeleteException_WhenRepositoryThrowsNutrientFoodAssociationDeleteException()
        {
            // Arrange
            int associationId = 1;
            _mockRepository.Setup(repo => repo.Delete(associationId)).Throws(new NutrientFoodAssociationDeleteException(""));

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceDeleteException>(() => _service.Delete(associationId));
            Assert.Equal("Error deleting nutrient-food association.", exception.Message);
        }

        [Fact]
        public void Delete_ThrowsNutrientFoodAssociationServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            int associationId = 1;
            _mockRepository.Setup(repo => repo.Delete(associationId)).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceException>(() => _service.Delete(associationId));
            Assert.Equal("An unexpected error occurred in NutrientFoodAssociationService.", exception.Message);
        }

        [Fact]
        public void AddRange_CallsRepositoryAddRangeOnce()
        {
            // Arrange
            var newAssociations = new List<NutrientFoodAssociation>
            {
                new NutrientFoodAssociation { idFood = 1, idTrackedItem = 1, amount = 10.5m },
                new NutrientFoodAssociation { idFood = 2, idTrackedItem = 2, amount = 5.2m },
                new NutrientFoodAssociation { idFood = 3, idTrackedItem = 3, amount = 7.8m }
            };

            // Act
            _service.AddRange(newAssociations);

            // Assert
            _mockRepository.Verify(repo => repo.AddRange(newAssociations), Times.Once);
        }

        [Fact]
        public void AddRange_ThrowsNutrientFoodAssociationServiceInsertException_WhenRepositoryThrowsNutrientFoodAssociationInsertException()
        {
            // Arrange
            var newAssociations = new List<NutrientFoodAssociation>
            {
                new NutrientFoodAssociation { idFood = 1, idTrackedItem = 1, amount = 10.5m },
                new NutrientFoodAssociation { idFood = 2, idTrackedItem = 2, amount = 5.2m },
                new NutrientFoodAssociation { idFood = 3, idTrackedItem = 3, amount = 7.8m }
            };
            _mockRepository.Setup(repo => repo.AddRange(newAssociations)).Throws(new NutrientFoodAssociationInsertException(""));

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceInsertException>(() => _service.AddRange(newAssociations));
            Assert.Equal("Error adding nutrient-food associations.", exception.Message);
        }

        [Fact]
        public void AddRange_ThrowsNutrientFoodAssociationServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            var newAssociations = new List<NutrientFoodAssociation>
            {
                new NutrientFoodAssociation { idFood = 1, idTrackedItem = 1, amount = 10.5m },
                new NutrientFoodAssociation { idFood = 2, idTrackedItem = 2, amount = 5.2m },
                new NutrientFoodAssociation { idFood = 3, idTrackedItem = 3, amount = 7.8m }
            };
            _mockRepository.Setup(repo => repo.AddRange(newAssociations)).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<NutrientFoodAssociationServiceException>(() => _service.AddRange(newAssociations));
            Assert.Equal("An unexpected error occurred in NutrientFoodAssociationService.", exception.Message);
        }
    }
}
