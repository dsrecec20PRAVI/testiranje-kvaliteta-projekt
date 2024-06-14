using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Moq;
using BusinessLayer.Services;
using DataLayer.Repositories;
using BusinessLayer.Exceptions;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Indexes;

namespace MacrosManagerTests.UnitTests.Services
{
    public class BiometricsLogsServiceTests
    {

        private readonly Mock<IBiometricsLogsRepository> _mockRepository;
        private readonly BiometricsLogsService _service;

        public BiometricsLogsServiceTests()
        {
            _mockRepository = new Mock<IBiometricsLogsRepository>();
            _service = new BiometricsLogsService(_mockRepository.Object);
        }

        [Fact]
        public void Constructor_WithoutArguments_InitializesRepository()
        {
            // Act
            var service = new BiometricsLogsService();

            // Assert
            Assert.NotNull(service);
        }

        [Fact]
        public void GetAll_ReturnsAllBiometricsLogs_WhenRepositoryReturnsData()
        {
            // Arrange
            var biometricsLogs = new List<BiometricsLog>
            {
                new BiometricsLog { id = 1, date = DateTime.Now, value = 70.5m, idUser = 1, idBiometrics = 1 },
                new BiometricsLog { id = 2, date = DateTime.Now, value = 65.2m, idUser = 1, idBiometrics = 2 },
                new BiometricsLog { id = 3, date = DateTime.Now, value = 80.3m, idUser = 2, idBiometrics = 1 }
            };
            _mockRepository.Setup(repo => repo.GetAll()).Returns(biometricsLogs);

            // Act
            var result = _service.GetAll();

            // Assert
            Assert.Equal(biometricsLogs.Count, result.Count);
            // Additional assertions can be made to check if the returned list matches the expected data.
        }

        [Fact]
        public void GetAll_ThrowsBiometricsLogsServiceRetrieveException_WhenRepositoryThrowsBiometricsLogsServiceRetrieveException()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetAll()).Throws(new BiometricsLogsServiceRetrieveException("Error fetching biometrics logs."));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceRetrieveException>(() => _service.GetAll());
            Assert.Equal("Error retrieving biometrics logs.", exception.Message);
        }

        [Fact]
        public void GetAll_ThrowsBiometricsLogsServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetAll()).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceException>(() => _service.GetAll());
            Assert.Equal("An unexpected error occurred in BiometricsLogsService.", exception.Message);
        }

        [Fact]
        public void GetAllFromUser_ReturnsBiometricsLogs_WhenRepositoryReturnsData()
        {
            // Arrange
            int userId = 1;
            var biometricsLogs = new List<BiometricsLog>
            {
                new BiometricsLog { id = 1, date = DateTime.Now, value = 70.5m, idUser = userId, idBiometrics = 1 },
                new BiometricsLog { id = 2, date = DateTime.Now, value = 65.2m, idUser = userId, idBiometrics = 2 },
                new BiometricsLog { id = 3, date = DateTime.Now, value = 80.3m, idUser = userId, idBiometrics = 1 }
            };
            _mockRepository.Setup(repo => repo.GetBiometricsLogByUserId(userId)).Returns(biometricsLogs);

            // Act
            var result = _service.GetAllFromUser(userId);

            // Assert
            Assert.Equal(biometricsLogs.Count, result.Count);
            // Additional assertions can be made to verify the contents of 'result' match 'biometricsLogs'
        }

        [Fact]
        public void GetAllFromUser_ThrowsBiometricsLogsServiceRetrieveException_WhenRepositoryThrowsBiometricsLogsServiceRetrieveException()
        {
            // Arrange
            int userId = 1;
            _mockRepository.Setup(repo => repo.GetBiometricsLogByUserId(userId)).Throws(new BiometricsLogsServiceRetrieveException("Error fetching biometrics logs."));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceRetrieveException>(() => _service.GetAllFromUser(userId));
            Assert.Equal("Error retrieving biometrics logs.", exception.Message);
        }

        [Fact]
        public void GetAllFromUser_ThrowsBiometricsLogsServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            int userId = 1;
            _mockRepository.Setup(repo => repo.GetBiometricsLogByUserId(userId)).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceException>(() => _service.GetAllFromUser(userId));
            Assert.Equal("An unexpected error occurred in BiometricsLogsService.", exception.Message);
        }

        [Fact]
        public void GetAllBiometricsLogs_ReturnsBiometricsLogs_WhenRepositoryReturnsData()
        {
            // Arrange
            var biometricsLogs = new List<BiometricsLog>
            {
                new BiometricsLog { id = 1, date = DateTime.Now, value = 70.5m, idUser = 1, idBiometrics = 1 },
                new BiometricsLog { id = 2, date = DateTime.Now, value = 65.2m, idUser = 1, idBiometrics = 2 },
                new BiometricsLog { id = 3, date = DateTime.Now, value = 80.3m, idUser = 2, idBiometrics = 1 }
            };
            _mockRepository.Setup(repo => repo.GetAllBiometricsLogs()).Returns(biometricsLogs);

            // Act
            var result = _service.GetAllBiometricsLogs();

            // Assert
            Assert.Equal(biometricsLogs.Count, result.Count);
            // Additional assertions can be made to verify the contents of 'result' match 'biometricsLogs'
        }

        [Fact]
        public void GetAllBiometricsLogs_ThrowsBiometricsLogsServiceRetrieveException_WhenRepositoryThrowsBiometricsLogsServiceRetrieveException()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetAllBiometricsLogs()).Throws(new BiometricsLogsServiceRetrieveException("Error fetching biometrics logs."));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceRetrieveException>(() => _service.GetAllBiometricsLogs());
            Assert.Equal("Error retrieving biometrics logs.", exception.Message);
        }

        [Fact]
        public void GetAllBiometricsLogs_ThrowsBiometricsLogsServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetAllBiometricsLogs()).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceException>(() => _service.GetAllBiometricsLogs());
            Assert.Equal("An unexpected error occurred in BiometricsLogsService.", exception.Message);
        }

        [Fact]
        public void Add_SetsIdAndCallsRepository_Add_WhenNoExceptionThrown()
        {
            // Arrange
            var newBiometricsLog = new BiometricsLog { };

            // Act
            _service.Add(newBiometricsLog);

            // Assert
            _mockRepository.Verify(repo => repo.Add(newBiometricsLog), Times.Once);
        }

        [Fact]
        public void Add_ThrowsBiometricsLogsServiceInsertException_WhenRepositoryThrowsBiometricsLogInsertException()
        {
            // Arrange
            var newBiometricsLog = new BiometricsLog { idUser = 1, idBiometrics = 1 };
            _mockRepository.Setup(repo => repo.Add(newBiometricsLog)).Throws(new BiometricsLogInsertException(""));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceInsertException>(() => _service.Add(newBiometricsLog));
            Assert.Equal("Error adding biometrics log.", exception.Message);
        }

        [Fact]
        public void Add_ThrowsBiometricsLogsServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            var newBiometricsLog = new BiometricsLog { idUser = 1, idBiometrics = 1 };
            _mockRepository.Setup(repo => repo.Add(newBiometricsLog)).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceException>(() => _service.Add(newBiometricsLog));
            Assert.Equal("An unexpected error occurred in BiometricsLogsService.", exception.Message);
        }

        [Fact]
        public void Update_CallsRepositoryUpdate_WhenNoExceptionThrown()
        {
            // Arrange
            var biometricsLog = new BiometricsLog { id = 1 };

            // Act
            _service.Update(biometricsLog);

            // Assert
            _mockRepository.Verify(repo => repo.Update(biometricsLog), Times.Once);
        }

        [Fact]
        public void Update_ThrowsBiometricsLogsServiceUpdateException_WhenRepositoryThrowsBiometricsLogUpdateException()
        {
            // Arrange
            var biometricsLog = new BiometricsLog { id = 1 };
            _mockRepository.Setup(repo => repo.Update(biometricsLog)).Throws(new BiometricsLogUpdateException(""));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceUpdateException>(() => _service.Update(biometricsLog));
            Assert.Equal("Error updating biometrics log.", exception.Message);
        }

        [Fact]
        public void Update_ThrowsBiometricsLogsServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            var biometricsLog = new BiometricsLog { id = 1 };
            _mockRepository.Setup(repo => repo.Update(biometricsLog)).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceException>(() => _service.Update(biometricsLog));
            Assert.Equal("An unexpected error occurred in BiometricsLogsService.", exception.Message);
        }

        [Fact]
        public void Delete_CallsRepositoryDelete_WhenNoExceptionThrown()
        {
            // Arrange
            var idToDelete = 1;

            // Act
            _service.Delete(idToDelete);

            // Assert
            _mockRepository.Verify(repo => repo.Delete(idToDelete), Times.Once);
        }

        [Fact]
        public void Delete_ThrowsBiometricsLogsServiceDeleteException_WhenRepositoryThrowsBiometricsLogDeleteException()
        {
            // Arrange
            var idToDelete = 1;
            _mockRepository.Setup(repo => repo.Delete(idToDelete)).Throws(new BiometricsLogDeleteException(""));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceDeleteException>(() => _service.Delete(idToDelete));
            Assert.Equal("Error deleting biometrics log.", exception.Message);
        }

        [Fact]
        public void Delete_ThrowsBiometricsLogsServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            var idToDelete = 1;
            _mockRepository.Setup(repo => repo.Delete(idToDelete)).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceException>(() => _service.Delete(idToDelete));
            Assert.Equal("An unexpected error occurred in BiometricsLogsService.", exception.Message);
        }

        [Fact]
        public void GetLogsByBiometric_ReturnsLogs_WhenRepositoryReturnsData()
        {
            // Arrange
            var biometric = new Biometric { id = 1 }; // Example biometric
            var expectedLogs = new List<BiometricsLog>
            {
                new BiometricsLog { id = 1, date = DateTime.Now, value = 70.5m, idUser = 1, idBiometrics = 1 },
                new BiometricsLog { id = 2, date = DateTime.Now, value = 65.2m, idUser = 1, idBiometrics = 1 },
                new BiometricsLog { id = 3, date = DateTime.Now, value = 80.3m, idUser = 2, idBiometrics = 1 }
            };
            _mockRepository.Setup(repo => repo.GetByBiometric(biometric, It.IsAny<User>())).Returns(expectedLogs);

            // Act
            var result = _service.GetLogsByBiometric(biometric);

            // Assert
            Assert.Equal(expectedLogs.Count, result.Count);
            // Additional assertions can be made to compare each returned log with expected data.
        }

        [Fact]
        public void GetLogsByBiometric_ThrowsBiometricsLogsServiceRetrieveException_WhenRepositoryThrowsBiometricsLogsServiceRetrieveException()
        {
            // Arrange
            var biometric = new Biometric { id = 1 }; // Example biometric
            _mockRepository.Setup(repo => repo.GetByBiometric(biometric, It.IsAny<User>())).Throws(new BiometricsLogsServiceRetrieveException("Error fetching biometrics logs."));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceRetrieveException>(() => _service.GetLogsByBiometric(biometric));
            Assert.Equal("Error retrieving biometrics logs.", exception.Message);
        }

        [Fact]
        public void GetLogsByBiometric_ThrowsBiometricsLogsServiceException_WhenRepositoryThrowsGeneralException()
        {
            // Arrange
            var biometric = new Biometric { id = 1 }; // Example biometric
            _mockRepository.Setup(repo => repo.GetByBiometric(biometric, It.IsAny<User>())).Throws(new Exception("General error."));

            // Act & Assert
            var exception = Assert.Throws<BiometricsLogsServiceException>(() => _service.GetLogsByBiometric(biometric));
            Assert.Equal("An unexpected error occurred in BiometricsLogsService.", exception.Message);
        }
    }
}
