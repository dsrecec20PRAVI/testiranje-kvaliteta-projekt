using DataLayer.Repositories;
using DataLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using Xunit;
using BusinessLayer.Services;
using BusinessLayer.Exceptions;
using DataLayer.Exceptions;

namespace MacrosManagerTests.UnitTests.Services
{
    public class IntakeGoalServiceTests
    {
        readonly IIntakeGoalRepository fakeRepository = A.Fake<IIntakeGoalRepository>();
        readonly IntakeGoal intakeGoal = new IntakeGoal { idUser = 1, idTrackedItem = 1, amount = 200 };

        [Fact]
        public void GetAll_GivenMethodIsCalled_ListOfIntakeGoalsIsReturned()
        {
            // Arrange
            var intakeGoalsList = new List<IntakeGoal>
            {
                new IntakeGoal { idUser = 1, idTrackedItem = 1, amount = 200 },
                new IntakeGoal { idUser = 2, idTrackedItem = 2, amount = 300 }
            };

            A.CallTo(() => fakeRepository.GetAll()).Returns(intakeGoalsList);
            var service = new IntakeGoalService(fakeRepository);

            // Act
            var result = service.GetAll();

            // Assert
            Assert.Equal(intakeGoalsList.ToString(), result.ToString());
        }

        [Fact]
        public void GetAll_GivenMethodIsCalledAndIntakeGoalExceptionIsCaught_ThrowsIntakeGoalServiceRetrieveException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.GetAll()).Throws(new IntakeGoalException("IntakeGoal error"));
            var service = new IntakeGoalService(fakeRepository);
            
            Action action = () => service.GetAll();

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceRetrieveException>(action);
        }

        [Fact]
        public void GetAll_GivenMethodIsCalledAndUnexpectedExceptionIsCaught_ThrowsIntakeGoalServiceException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.GetAll()).Throws(new Exception("Unexpected error"));
            var service = new IntakeGoalService(fakeRepository);

            Action action = () => service.GetAll();

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceException>(action);
        }

        [Fact]
        public void GetAllByUserId_GivenMethodIsCalled_ListOfIntakeGoalsIsReturned()
        {
            // Arrange
            var userId = 1;
            var intakeGoalsList = new List<IntakeGoal>
            {
                new IntakeGoal { idUser = 1, idTrackedItem = 1, amount = 200 },
                new IntakeGoal { idUser = 1, idTrackedItem = 2, amount = 300 }
            };

            A.CallTo(() => fakeRepository.GetByUserId(userId)).Returns(intakeGoalsList);
            var service = new IntakeGoalService(fakeRepository);

            // Act
            var result = service.GetAllByUserId(userId);

            // Assert
            Assert.Equal(intakeGoalsList.ToString(), result.ToString());
        }

        [Fact]
        public void GetAllByUserId_GivenMethodIsCalledAndIntakeGoalExceptionIsCaught_ThrowsIntakeGoalServiceRetrieveException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.GetByUserId(userId)).Throws(new IntakeGoalException("IntakeGoal error"));
            var service = new IntakeGoalService(fakeRepository);
            
            Action action = () => service.GetAllByUserId(userId);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceRetrieveException>(action);
        }

        [Fact]
        public void GetAllByUserId_GivenMethodIsCalledAndUnexpectedExceptionIsCaught_ThrowsIntakeGoalServiceException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.GetByUserId(userId)).Throws(new Exception("Unexpected error"));
            var service = new IntakeGoalService(fakeRepository);

            Action action = () => service.GetAllByUserId(userId);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceException>(action);
        }

        [Fact]
        public void Add_GivenAddIsCalledWithValidIntakeGoal_NoErrorsAreThrown()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Add(intakeGoal)).DoesNothing();
            var service = new IntakeGoalService(fakeRepository);

            // Act & Assert
            var exception = Record.Exception(() => service.Add(intakeGoal));
            Assert.Null(exception);
        }

        [Fact]
        public void Add_GivenAddIsCalledAndIntakeGoalInsertExceptionIsCaught_ThrowsIntakeGoalServiceInsertException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Add(intakeGoal)).Throws(new IntakeGoalInsertException("Insert error"));
            var service = new IntakeGoalService(fakeRepository);

            Action action = () => service.Add(intakeGoal);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceInsertException>(action);
        }

        [Fact]
        public void Add_GivenAddIsCalledAndUnexpectedExceptionIsCaught_ThrowsIntakeGoalServiceException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Add(intakeGoal)).Throws(new Exception("Unexpected error"));
            var service = new IntakeGoalService(fakeRepository);

            Action action = () => service.Add(intakeGoal);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceException>(action);
        }

        [Fact]
        public void Update_GivenUpdateIsCalledWithValidIntakeGoal_NoErrorsAreThrown()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Update(intakeGoal)).DoesNothing();
            var service = new IntakeGoalService(fakeRepository);

            // Act
            var exception = Record.Exception(() => service.Update(intakeGoal));

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void Update_GivenUpdateIsCalledAndIntakeGoalUpdateExceptionIsCaught_ThrowsIntakeGoalServiceUpdateException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Update(intakeGoal)).Throws(new IntakeGoalUpdateException("Update error"));
            var service = new IntakeGoalService(fakeRepository);

            Action action = () => service.Update(intakeGoal);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceUpdateException>(action);
        }

        [Fact]
        public void Update_GivenUpdateIsCalledAndUnexpectedExceptionIsCaught_ThrowsIntakeGoalServiceException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Update(intakeGoal)).Throws(new Exception("Unexpected error"));
            var service = new IntakeGoalService(fakeRepository);

            Action action = () => service.Update(intakeGoal);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceException>(action);
        }

        [Fact]
        public void Delete_GivenDeleteIsCalledWithValidId_NoErrorsAreThrown()
        {
            // Arrange
            var id = 1;
            A.CallTo(() => fakeRepository.Delete(id)).DoesNothing();
            var service = new IntakeGoalService(fakeRepository);

            // Act & Assert
            var exception = Record.Exception(() => service.Delete(id));
            Assert.Null(exception);
        }

        [Fact]
        public void Delete_GivenDeleteIsCalledAndIntakeGoalDeleteExceptionIsCaught_ThrowsIntakeGoalServiceDeleteException()
        {
            // Arrange
            var id = 1;
            A.CallTo(() => fakeRepository.Delete(id)).Throws(new IntakeGoalDeleteException("Delete error"));
            var service = new IntakeGoalService(fakeRepository);

            Action action = () => service.Delete(id);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceDeleteException>(action);
        }

        [Fact]
        public void Delete_GivenDeleteIsCalledAndUnexpectedExceptionIsCaught_ThrowsIntakeGoalServiceException()
        {
            // Arrange
            var id = 1;
            A.CallTo(() => fakeRepository.Delete(id)).Throws(new Exception("Unexpected error"));
            var service = new IntakeGoalService(fakeRepository);

            Action action = () => service.Delete(id);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceException>(action);
        }

        [Fact]
        public void GetAllActiveByUserId_GivenMethodIsCalled_ListOfActiveIntakeGoalsIsReturned()
        {
            // Arrange
            var userId = 1;
            var intakeGoalsList = new List<IntakeGoal>
            {
                new IntakeGoal { idUser = 1, idTrackedItem = 1, amount = 200, endDate = DateTime.Today.AddDays(1) },
                new IntakeGoal { idUser = 1, idTrackedItem = 2, amount = 300, endDate = DateTime.Today.AddDays(1) }
            };

            A.CallTo(() => fakeRepository.GetAllActiveByUserId(userId)).Returns(intakeGoalsList);
            var service = new IntakeGoalService(fakeRepository);

            // Act
            var result = service.GetAllActiveByUserId(userId);

            // Assert
            Assert.Equal(intakeGoalsList.ToString(), result.ToString());
        }

        [Fact]
        public void GetAllActiveByUserId_GivenMethodIsCalledAndIntakeGoalExceptionIsCaught_ThrowsIntakeGoalServiceRetrieveException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.GetAllActiveByUserId(userId)).Throws(new IntakeGoalException("IntakeGoal error"));
            var service = new IntakeGoalService(fakeRepository);
            
            Action action = () => service.GetAllActiveByUserId(userId);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceRetrieveException>(action);
        }

        [Fact]
        public void GetAllActiveByUserId_GivenMethodIsCalledAndUnexpectedExceptionIsCaught_ThrowsIntakeGoalServiceException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.GetAllActiveByUserId(userId)).Throws(new Exception("Unexpected error"));
            var service = new IntakeGoalService(fakeRepository);

            Action action = () => service.GetAllActiveByUserId(userId);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceException>(action);
        }

        [Fact]
        public void GetAllEndedByUserId_GivenMethodIsCalled_ListOfEndedIntakeGoalsIsReturned()
        {
            // Arrange
            var userId = 1;
            var intakeGoalsList = new List<IntakeGoal>
            {
                new IntakeGoal { idUser = 1, idTrackedItem = 1, amount = 200, endDate = DateTime.Today.AddDays(-1) },
                new IntakeGoal { idUser = 1, idTrackedItem = 2, amount = 300, endDate = DateTime.Today.AddDays(-1) }
            };

            A.CallTo(() => fakeRepository.GetAllEndedByUserId(userId)).Returns(intakeGoalsList);
            var service = new IntakeGoalService(fakeRepository);

            // Act
            var result = service.GetAllEndedByUserId(userId);

            // Assert
            Assert.Equal(intakeGoalsList.ToString(), result.ToString());
        }

        [Fact]
        public void GetAllEndedByUserId_GivenMethodIsCalledAndIntakeGoalExceptionIsCaught_ThrowsIntakeGoalServiceRetrieveException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.GetAllEndedByUserId(userId)).Throws(new IntakeGoalException("IntakeGoal error"));
            var service = new IntakeGoalService(fakeRepository);
            
            Action action = () => service.GetAllEndedByUserId(userId);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceRetrieveException>(action);
        }

        [Fact]
        public void GetAllEndedByUserId_GivenMethodIsCalledAndUnexpectedExceptionIsCaught_ThrowsIntakeGoalServiceException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.GetAllEndedByUserId(userId)).Throws(new Exception("Unexpected error"));
            var service = new IntakeGoalService(fakeRepository);

            Action action = () => service.GetAllEndedByUserId(userId);

            // Act
            // Assert
            Assert.Throws<IntakeGoalServiceException>(action);
        }
    }
}