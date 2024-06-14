using DataLayer.Repositories;
using DataLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using BusinessLayer.Services;
using BusinessLayer.Exceptions;
using DataLayer.Exceptions;

namespace MacrosManagerTests.UnitTests.Services
{
    public class BiometricServiceTests
    {
        [Fact]
        public void GetAll_GivenMethodIsCalled_ListOfBiometricsIsReturned()
        {
            //Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            var biometricsList = new List<Biometric>
            {
                new Biometric { name = "Weight", description = "Weight of the person." },
                new Biometric { name = "Height", description = "Height of the person." }
            };

            A.CallTo(() => fakeRepository.GetAll()).Returns(biometricsList);
            var service = new BiometricService(fakeRepository);

            //Act
            var result = service.GetAll();

            //Assert
            Assert.Equal(biometricsList.ToString(), result.ToString());
        }

        [Fact]
        public void GetAll_GivenMethodIsCalledAndBiometricExceptionIsCaught_ThrowsBiometricServiceRetrieveException()
        {
            //Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            A.CallTo(() => fakeRepository.GetAll()).Throws(new BiometricException("Biometric error"));
            var service = new BiometricService(fakeRepository);
            
            Action action = () => service.GetAll();

            //Act
            //Assert
            Assert.Throws<BiometricServiceRetrieveException>(action);
        }

        [Fact]
        public void GetAll_GivenMethodIsCalledAndUnexpectedExceptionIsCaught_ThrowsBiometricServiceException()
        {
            // Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            A.CallTo(() => fakeRepository.GetAll()).Throws(new Exception("Unexpected error"));
            var service = new BiometricService(fakeRepository);

            Action action = () => service.GetAll();

            // Act
            // Assert
            Assert.Throws<BiometricServiceException>(action);
        }

        [Fact]
        public void Add_GivenAddIsCalledWithValidBiometric_NoErrorsAreThrown()
        {
            // Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            var biometric = new Biometric { name = "Height", description = "Height of the person." };

            A.CallTo(() => fakeRepository.Add(biometric)).DoesNothing();
            var service = new BiometricService(fakeRepository);

            // Act & Assert
            var exception = Record.Exception(() => service.Add(biometric));
            Assert.Null(exception);
        }

        [Fact]
        public void Add_GivenAddIsCalledAndBiometricInsertExceptionIsCaught_ThrowsBiometricServiceInsertException()
        {
            // Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            var biometric = new Biometric { name = "Height", description = "Height of the person." };
            A.CallTo(() => fakeRepository.Add(biometric)).Throws(new BiometricInsertException("Insert error"));
            var service = new BiometricService(fakeRepository);

            Action action = () => service.Add(biometric);

            // Act
            // Assert
            Assert.Throws<BiometricServiceInsertException>(action);
        }

        [Fact]
        public void Add_GivenAddIsCalledAndUnexpectedExceptionIsCaught_ThrowsBiometricServiceException()
        {
            // Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            var biometric = new Biometric { name = "Height", description = "Height of the person." };
            A.CallTo(() => fakeRepository.Add(biometric)).Throws(new Exception("Unexpected error"));
            var service = new BiometricService(fakeRepository);

            Action action = () => service.Add(biometric);

            // Act
            // Assert
            Assert.Throws<BiometricServiceException>(action);
        }

        [Fact]
        public void Update_GivenUpdateIsCalledWithValidBiometric_NoErrorsAreThrown()
        {
            // Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            var biometric = new Biometric { name = "Height", description = "Height of the person." };

            A.CallTo(() => fakeRepository.Update(biometric)).DoesNothing();
            var service = new BiometricService(fakeRepository);

            // Act & Assert
            var exception = Record.Exception(() => service.Update(biometric));
            Assert.Null(exception);
        }

        [Fact]
        public void Update_GivenUpdateIsCalledAndBiometricUpdateExceptionIsCaught_ThrowsBiometricServiceUpdateException()
        {
            // Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            var biometric = new Biometric { name = "Height", description = "Height of the person." };
            A.CallTo(() => fakeRepository.Update(biometric)).Throws(new BiometricUpdateException("Update error"));
            var service = new BiometricService(fakeRepository);

            Action action = () => service.Update(biometric);

            // Act
            // Assert
            Assert.Throws<BiometricServiceUpdateException>(action);
        }

        [Fact]
        public void Update_GivenUpdateIsCalledAndUnexpectedExceptionIsCaught_ThrowsBiometricServiceException()
        {
            // Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            var biometric = new Biometric { name = "Height", description = "Height of the person." };
            A.CallTo(() => fakeRepository.Update(biometric)).Throws(new Exception("Unexpected error"));
            var service = new BiometricService(fakeRepository);

            Action action = () => service.Update(biometric);

            // Act
            // Assert
            Assert.Throws<BiometricServiceException>(action);
        }

        [Fact]
        public void Delete_GivenDeleteIsCalledWithValidBiometric_NoErrorsAreThrown()
        {
            // Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            var id = 1;
            A.CallTo(() => fakeRepository.Delete(id)).DoesNothing();
            var service = new BiometricService(fakeRepository);

            // Act & Assert
            var exception = Record.Exception(() => service.Delete(id));
            Assert.Null(exception);
        }

        [Fact]
        public void Delete_GivenDeleteIsCalledAndBiometricDeleteExceptionIsCaught_ThrowsBiometricServiceDeleteException()
        {
            // Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            var id = 1;
            A.CallTo(() => fakeRepository.Delete(id)).Throws(new BiometricDeleteException("Delete error"));
            var service = new BiometricService(fakeRepository);

            Action action = () => service.Delete(id);

            // Act
            // Assert
            Assert.Throws<BiometricServiceDeleteException>(action);
        }

        [Fact]
        public void Delete_GivenDeleteIsCalledAndUnexpectedExceptionIsCaught_ThrowsBiometricServiceException()
        {
            // Arrange
            var fakeRepository = A.Fake<IRepository<Biometric>>();
            var id = 1;
            A.CallTo(() => fakeRepository.Delete(id)).Throws(new Exception("Unexpected error"));
            var service = new BiometricService(fakeRepository);

            Action action = () => service.Delete(id);

            // Act
            // Assert
            Assert.Throws<BiometricServiceException>(action);
        }
    }
}
