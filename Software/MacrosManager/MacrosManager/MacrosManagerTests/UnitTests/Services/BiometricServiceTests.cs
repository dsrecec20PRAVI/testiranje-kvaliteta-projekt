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

namespace MacrosManagerTests.UnitTests.Services
{
    public class BiometricServiceTests
    {
        [Fact]
        public void BiometricService_GivenGetAllIsCalled_ListOfBiometricsIsReturned()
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
    }
}
