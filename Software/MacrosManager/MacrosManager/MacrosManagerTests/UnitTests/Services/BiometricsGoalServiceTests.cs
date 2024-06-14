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
    public class BiometricsGoalServiceTests
    {
        readonly IBiometricsGoalRepository fakeRepository = A.Fake<IBiometricsGoalRepository>();
        readonly BiometricsGoal biometricsGoal = new BiometricsGoal { idUser = 1, idBiometrics = 1, endAmount = 20 };

        [Fact]
        public void GetAll_GivenMethodIsCalled_ListOfBiometricsGoalsIsReturned()
        {
            // Arrange
            var biometricsGoalsList = new List<BiometricsGoal>
            {
                new BiometricsGoal { idUser = 1, idBiometrics = 1, endAmount = 20 },
                new BiometricsGoal { idUser = 1, idBiometrics = 2, endAmount = 30 }
            };

            A.CallTo(() => fakeRepository.GetAll()).Returns(biometricsGoalsList);
            var service = new BiometricsGoalService(fakeRepository);

            // Act
            var result = service.GetAll();

            // Assert
            Assert.Equal(biometricsGoalsList.ToString(), result.ToString());
        }

        [Fact]
        public void GetAll_GivenMethodIsCalledAndBiometricGoalExceptionIsCaught_ThrowsBiometricsGoalServiceRetrieveException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.GetAll()).Throws(new BiometricsGoalException("Biometric error"));
            var service = new BiometricsGoalService(fakeRepository);
            
            Action action = () => service.GetAll();

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceRetrieveException>(action);
        }

        [Fact]
        public void GetAll_GivenMethodIsCalledAndUnexpectedExceptionIsCaught_ThrowsBiometricsGoalServiceException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.GetAll()).Throws(new Exception("Unexpected error"));
            var service = new BiometricsGoalService(fakeRepository);

            Action action = () => service.GetAll();

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceException>(action);
        }

        [Fact]
        public void Add_GivenAddIsCalledWithValidBiometricsGoal_NoErrorsAreThrown()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Add(biometricsGoal)).DoesNothing();
            var service = new BiometricsGoalService(fakeRepository);

            // Act & Assert
            var exception = Record.Exception(() => service.Add(biometricsGoal));
            Assert.Null(exception);
        }

        [Fact]
        public void Add_GivenAddIsCalledAndBiometricsGoalInsertExceptionIsCaught_ThrowsBiometricsGoalServiceInsertException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Add(biometricsGoal)).Throws(new BiometricsGoalInsertException("Insert error"));
            var service = new BiometricsGoalService(fakeRepository);

            Action action = () => service.Add(biometricsGoal);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceInsertException>(action);
        }

        [Fact]
        public void Add_GivenAddIsCalledAndUnexpectedExceptionIsCaught_ThrowsBiometricsGoalServiceException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Add(biometricsGoal)).Throws(new Exception("Unexpected error"));
            var service = new BiometricsGoalService(fakeRepository);

            Action action = () => service.Add(biometricsGoal);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceException>(action);
        }

        [Fact]
        public void Update_GivenUpdateIsCalledWithValidBiometricsGoal_NoErrorsAreThrown()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Update(biometricsGoal)).DoesNothing();
            var service = new BiometricsGoalService(fakeRepository);

            // Act & Assert
            var exception = Record.Exception(() => service.Update(biometricsGoal));
            Assert.Null(exception);
        }

        [Fact]
        public void Update_GivenUpdateIsCalledAndBiometricsGoalUpdateExceptionIsCaught_ThrowsBiometricsGoalServiceUpdateException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Update(biometricsGoal)).Throws(new BiometricsGoalUpdateException("Update error"));
            var service = new BiometricsGoalService(fakeRepository);

            Action action = () => service.Update(biometricsGoal);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceUpdateException>(action);
        }

        [Fact]
        public void Update_GivenUpdateIsCalledAndUnexpectedExceptionIsCaught_ThrowsBiometricsGoalServiceException()
        {
            // Arrange
            A.CallTo(() => fakeRepository.Update(biometricsGoal)).Throws(new Exception("Unexpected error"));
            var service = new BiometricsGoalService(fakeRepository);

            Action action = () => service.Update(biometricsGoal);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceException>(action);
        }

        [Fact]
        public void Delete_GivenDeleteIsCalledWithValidId_NoErrorsAreThrown()
        {
            // Arrange
            var id = 1;
            A.CallTo(() => fakeRepository.Delete(id)).DoesNothing();
            var service = new BiometricsGoalService(fakeRepository);

            // Act & Assert
            var exception = Record.Exception(() => service.Delete(id));
            Assert.Null(exception);
        }

        [Fact]
        public void Delete_GivenDeleteIsCalledAndBiometricsGoalDeleteExceptionIsCaught_ThrowsBiometricsGoalServiceDeleteException()
        {
            // Arrange
            var id = 1;
            A.CallTo(() => fakeRepository.Delete(id)).Throws(new BiometricsGoalDeleteException("Delete error"));
            var service = new BiometricsGoalService(fakeRepository);

            Action action = () => service.Delete(id);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceDeleteException>(action);
        }

        [Fact]
        public void Delete_GivenDeleteIsCalledAndUnexpectedExceptionIsCaught_ThrowsBiometricsGoalServiceException()
        {
            // Arrange
            var id = 1;
            A.CallTo(() => fakeRepository.Delete(id)).Throws(new Exception("Unexpected error"));
            var service = new BiometricsGoalService(fakeRepository);

            Action action = () => service.Delete(id);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceException>(action);
        }

        [Fact]
        public void GetAllByUserId_GivenMethodIsCalledWithValidUserId_ListOfBiometricsGoalsIsReturned()
        {
            // Arrange
            var userId = 1;
            var biometricsGoalsList = new List<BiometricsGoal>
            {
                new BiometricsGoal { idUser = 1, idBiometrics = 1, endAmount = 20 },
                new BiometricsGoal { idUser = 1, idBiometrics = 2, endAmount = 30 }
            };

            A.CallTo(() => fakeRepository.GetAllByUserId(userId)).Returns(biometricsGoalsList);
            var service = new BiometricsGoalService(fakeRepository);

            // Act
            var result = service.GetAllByUserId(userId);

            // Assert
            Assert.Equal(biometricsGoalsList.ToString(), result.ToString());
        }

        [Fact]
        public void GetAllByUserId_GivenMethodIsCalledAndBiometricsGoalExceptionIsCaught_ThrowsBiometricsGoalServiceRetrieveException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.GetAllByUserId(userId)).Throws(new BiometricsGoalException("Biometric error"));
            var service = new BiometricsGoalService(fakeRepository);
    
            Action action = () => service.GetAllByUserId(userId);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceRetrieveException>(action);
        }

        [Fact]
        public void GetAllByUserId_GivenMethodIsCalledAndUnexpectedExceptionIsCaught_ThrowsBiometricsGoalServiceException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.GetAllByUserId(userId)).Throws(new Exception("Unexpected error"));
            var service = new BiometricsGoalService(fakeRepository);

            Action action = () => service.GetAllByUserId(userId);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceException>(action);
        }

        [Fact]
        public void GetAllActiveByUserId_GivenMethodIsCalledWithValidUserId_ListOfActiveBiometricsGoalsIsReturned()
        {
            // Arrange
            var userId = 1;
            var biometricsGoalsList = new List<BiometricsGoal>
            {
                new BiometricsGoal { idUser = 1, idBiometrics = 1, endAmount = 20 },
                new BiometricsGoal { idUser = 1, idBiometrics = 2, endAmount = 30 }
            };

            A.CallTo(() => fakeRepository.getAllActiveByUserId(userId)).Returns(biometricsGoalsList);
            var service = new BiometricsGoalService(fakeRepository);

            // Act
            var result = service.GetAllActiveByUserId(userId);

            // Assert
            Assert.Equal(biometricsGoalsList.ToString(), result.ToString());
        }

        [Fact]
        public void GetAllActiveByUserId_GivenMethodIsCalledAndBiometricsGoalExceptionIsCaught_ThrowsBiometricsGoalServiceRetrieveException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.getAllActiveByUserId(userId)).Throws(new BiometricsGoalException("Biometric error"));
            var service = new BiometricsGoalService(fakeRepository);
    
            Action action = () => service.GetAllActiveByUserId(userId);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceRetrieveException>(action);
        }

        [Fact]
        public void GetAllActiveByUserId_GivenMethodIsCalledAndUnexpectedExceptionIsCaught_ThrowsBiometricsGoalServiceException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.getAllActiveByUserId(userId)).Throws(new Exception("Unexpected error"));
            var service = new BiometricsGoalService(fakeRepository);

            Action action = () => service.GetAllActiveByUserId(userId);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceException>(action);
        }

        [Fact]
        public void GetAllEndedByUserId_GivenMethodIsCalled_ListOfEndedBiometricsGoalsIsReturned()
        {
            // Arrange
            var userId = 1;
            var biometricsGoalsList = new List<BiometricsGoal>
            {
                new BiometricsGoal { idUser = 1, idBiometrics = 1, endAmount = 20 },
                new BiometricsGoal { idUser = 1, idBiometrics = 2, endAmount = 30 }
            };

            A.CallTo(() => fakeRepository.getAllEndedByUserId(userId)).Returns(biometricsGoalsList);
            var service = new BiometricsGoalService(fakeRepository);

            // Act
            var result = service.GetAllEndedByUserId(userId);

            // Assert
            Assert.Equal(biometricsGoalsList.ToString(), result.ToString());
        }

        [Fact]
        public void GetAllEndedByUserId_GivenMethodIsCalledAndBiometricsGoalExceptionIsCaught_ThrowsBiometricsGoalServiceRetrieveException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.getAllEndedByUserId(userId)).Throws(new BiometricsGoalException("Biometric error"));
            var service = new BiometricsGoalService(fakeRepository);
    
            Action action = () => service.GetAllEndedByUserId(userId);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceRetrieveException>(action);
        }

        [Fact]
        public void GetAllEndedByUserId_GivenMethodIsCalledAndUnexpectedExceptionIsCaught_ThrowsBiometricsGoalServiceException()
        {
            // Arrange
            var userId = 1;
            A.CallTo(() => fakeRepository.getAllEndedByUserId(userId)).Throws(new Exception("Unexpected error"));
            var service = new BiometricsGoalService(fakeRepository);

            Action action = () => service.GetAllEndedByUserId(userId);

            // Act
            // Assert
            Assert.Throws<BiometricsGoalServiceException>(action);
        }
    }
}