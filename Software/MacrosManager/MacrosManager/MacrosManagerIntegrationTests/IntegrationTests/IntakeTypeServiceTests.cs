using BusinessLayer.Services;
using DataLayer;
using MacrosManagerIntegrationTests.DatabaseManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerIntegrationTests.IntegrationTests
{
    public class IntakeTypeServiceTests
    {

        public IntakeTypeServiceTests()
        {
            IntakeTypeServiceDatabaseManager.Instance.Clear();
            IntakeTypeServiceDatabaseManager.Instance.AddMockData();
        }

        private IntakeTypeService InitializeIntakeType()
        {
            var intakeTypeService = new IntakeTypeService();
            return intakeTypeService;
        }

        [Fact]
        public void GetAll_WhenCalled_ReturnsIntakeTypes()
        {
            // Arrange
            var intakeTypeService = InitializeIntakeType();

            // Act
            var intakeTypes = intakeTypeService.GetAll();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.NotNull(intakeTypes);
                Assert.NotEmpty(intakeTypes);
            });
        }
        [Fact]
        public void Get_GivenIntakeTypeIdExists_ReturnsIntakeType()
        {
            // Arrange
            var intakeTypeService = InitializeIntakeType();
            var intakeTypeId = 3;

            // Act
            var intakeType = intakeTypeService.Get(intakeTypeId);

            // Assert
            Assert.NotNull(intakeType);
        }
        [Fact]
        public void Add_GivenIntakeTypeNotExists_AddsIntakeType()
        {
            // Arrange
            var intakeTypeService = InitializeIntakeType();
            var intakeType = new IntakeType
            {
                id = 3,
                type = "Test"
            };

            // Act
            intakeTypeService.Add(intakeType);

            // Assert
            Assert.NotNull(intakeTypeService.Get(intakeType.id));
        }
        [Fact]
        public void Update_GivenIntakeTypeExists_UpdatesIntakeType()
        {
            // Arrange
            var intakeTypeService = InitializeIntakeType();
            var intakeType = intakeTypeService.Get(1);
            intakeType.type = "Test";

            // Act
            intakeTypeService.Update(intakeType);

            // Assert
            Assert.Equal("Test", intakeTypeService.Get(1).type);
        }
        [Fact]
        public void Delete_GivenIntakeTypeExists_DeletesIntakeType()
        {
            // Arrange
            var intakeTypeService = InitializeIntakeType();
            var intakeTypeId = 3;

            // Act
            intakeTypeService.Delete(intakeTypeId);

            // Assert
            Assert.Null(intakeTypeService.Get(intakeTypeId));
        }
    }
}
