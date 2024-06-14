using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests.Services
{
    public class IntakeTypeServiceTests
    {
        [Fact]
        public void IntakeTypeService_WhenIntakeTypeServiceIsCreated_CreatesIntakeTypeService()
        {
            // Arrange
            var intakeTypeService = new IntakeTypeService();
            // Act
            // Assert
            Assert.NotNull(intakeTypeService);
        }
        [Fact]
        public void GetAll_WhenCalled_ReturnsAllIntakeTypes()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            var intakeTypes = new List<IntakeType> { new IntakeType { id = 1, type = "Breakfast" }, new IntakeType { id = 2, type = "Lunch" } };
            A.CallTo(() => repo.GetAll()).Returns(intakeTypes);
            // Act
            var result = intakeTypeService.GetAll();
            // Assert
            Assert.Equal(intakeTypes, result);
        }
        [Fact]
        public void GetAll_GivenErrorInRetrievingIntakeTypes_ThrowsIntakeTypeServiceRetrieveException()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            A.CallTo(() => repo.GetAll()).Throws(new IntakeTypeException("Error retrieving intake types."));
            // Act
            Action result = () => intakeTypeService.GetAll();
            // Assert
            Assert.Throws<IntakeTypeServiceRetrieveException>(result);
        }
        [Fact]
        public void GetAll_GivenUnexpectedError_ThrowsIntakeTypeServiceException()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            A.CallTo(() => repo.GetAll()).Throws(new Exception("An unexpected error occurred."));
            // Act
            Action result = () => intakeTypeService.GetAll();
            // Assert
            Assert.Throws<IntakeTypeServiceException>(result);
        }
        [Fact]
        public void Get_GivenIntakeTypeId_ReturnsIntakeType()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            var intakeType = new IntakeType { id = 1, type = "Breakfast" };
            A.CallTo(() => repo.GetById(1)).Returns(intakeType);

            // Act
            var result = intakeTypeService.Get(1);

            // Assert
            Assert.Equal(intakeType, result);
        }
        [Fact]
        public void Get_GivenErrorInRetrievingIntakeType_ThrowsIntakeTypeServiceRetrieveException()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            A.CallTo(() => repo.GetById(1)).Throws(new IntakeTypeException("Error retrieving intake type."));
            // Act
            Action result = () => intakeTypeService.Get(1);
            // Assert
            Assert.Throws<IntakeTypeServiceRetrieveException>(result);
        }
        [Fact]
        public void Get_GivenUnexpectedError_ThrowsIntakeTypeServiceException()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            A.CallTo(() => repo.GetById(1)).Throws(new Exception("An unexpected error occurred."));
            // Act
            Action result = () => intakeTypeService.Get(1);
            // Assert
            Assert.Throws<IntakeTypeServiceException>(result);
        }
        [Fact]
        public void Add_GivenNewIntakeType_AddsIntakeType()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            var intakeType = new IntakeType { id = 1, type = "Breakfast" };
            // Act
            intakeTypeService.Add(intakeType);
            // Assert
            A.CallTo(() => repo.Add(intakeType)).MustHaveHappenedOnceExactly();
        }
        [Fact]
        public void Add_GivenErrorInAddingIntakeType_ThrowsIntakeTypeServiceInsertException()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            var intakeType = new IntakeType { id = 1, type = "Breakfast" };
            var exIntake = new Exception();
            A.CallTo(() => repo.Add(intakeType)).Throws(new IntakeTypeInsertException("Error adding intake type.", exIntake));
            // Act
            Action result = () => intakeTypeService.Add(intakeType);
            // Assert
            Assert.Throws<IntakeTypeServiceInsertException>(result);
        }
        [Fact]
        public void Add_GivenUnexpectedError_ThrowsIntakeTypeServiceException()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            var intakeType = new IntakeType { id = 1, type = "Breakfast" };
            A.CallTo(() => repo.Add(intakeType)).Throws(new Exception("An unexpected error occurred."));
            // Act
            Action result = () => intakeTypeService.Add(intakeType);
            // Assert
            Assert.Throws<IntakeTypeServiceException>(result);
        }
        [Fact]
        public void Update_GivenIntakeTypeToUpdate_UpdatesIntakeType()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            var intakeType = new IntakeType { id = 1, type = "Breakfast" };
            // Act
            intakeTypeService.Update(intakeType);
            // Assert
            A.CallTo(() => repo.Update(intakeType)).MustHaveHappenedOnceExactly();
        }
        [Fact]
        public void Update_GivenErrorInUpdatingIntakeType_ThrowsIntakeTypeServiceUpdateException()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            var intakeType = new IntakeType { id = 1, type = "Breakfast" };
            var exIntake = new Exception();
            A.CallTo(() => repo.Update(intakeType)).Throws(new IntakeTypeUpdateException("Error updating intake type.", exIntake));
            // Act
            Action result = () => intakeTypeService.Update(intakeType);
            // Assert
            Assert.Throws<IntakeTypeServiceUpdateException>(result);
        }
        [Fact]
        public void Update_GivenUnexpectedError_ThrowsIntakeTypeServiceException()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            var intakeType = new IntakeType { id = 1, type = "Breakfast" };
            A.CallTo(() => repo.Update(intakeType)).Throws(new Exception("An unexpected error occurred."));
            // Act
            Action result = () => intakeTypeService.Update(intakeType);
            // Assert
            Assert.Throws<IntakeTypeServiceException>(result);
        }
        [Fact]
        public void Delete_GivenIntakeTypeId_DeletesIntakeType()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            // Act
            intakeTypeService.Delete(1);
            // Assert
            A.CallTo(() => repo.Delete(1)).MustHaveHappenedOnceExactly();
        }
        [Fact]
        public void Delete_GivenErrorInDeletingIntakeType_ThrowsIntakeTypeServiceDeleteException()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            var exIntake = new Exception();
            A.CallTo(() => repo.Delete(1)).Throws(new IntakeTypeDeleteException("Error deleting intake type.", exIntake));
            // Act
            Action result = () => intakeTypeService.Delete(1);
            // Assert
            Assert.Throws<IntakeTypeServiceDeleteException>(result);
        }
        [Fact]
        public void Delete_GivenUnexpectedError_ThrowsIntakeTypeServiceException()
        {
            // Arrange
            var repo = A.Fake<IIntakeTypeRepository>();
            var intakeTypeService = new IntakeTypeService(repo);
            A.CallTo(() => repo.Delete(1)).Throws(new Exception("An unexpected error occurred."));
            // Act
            Action result = () => intakeTypeService.Delete(1);
            // Assert
            Assert.Throws<IntakeTypeServiceException>(result);
        }
    }
}
