using BusinessLayer.Exceptions;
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
    public class MeasuringUnitServiceTests
    {
        public MeasuringUnitServiceTests()
        {
            MeasuringUnitDatabaseManager.Instance.Clear();
            MeasuringUnitDatabaseManager.Instance.AddMockData();
        }

        [Fact]
        public void AddMeasuringUnit_WhenMeasuringUnitIsValid_ShouldAddMeasuringUnit()
        {
            var measuringUnitService = new MeasuringUnitService();
            var measuringUnit = new MeasuringUnit { name = "Unit", abbreviation = "u" };

            measuringUnitService.Add(measuringUnit);

            var addedMeasuringUnit = measuringUnitService.Get(9); 
            Assert.NotNull(addedMeasuringUnit);
            Assert.Equal(measuringUnit.name, addedMeasuringUnit.name);
        }

        [Fact]
        public void AddMeasuringUnit_WhenMeasuringUnitIsNotValid_ShouldThrowException()
        {
            var measuringUnitService = new MeasuringUnitService();
            var measuringUnit = new MeasuringUnit { }; 

            Assert.Throws<MeasuringUnitServiceInsertException>(() => measuringUnitService.Add(measuringUnit));
        }

        [Fact]
        public void GetMeasuringUnit_WhenMeasuringUnitExists_ShouldReturnMeasuringUnit()
        {
            var measuringUnitService = new MeasuringUnitService();

            var result = measuringUnitService.Get(8);

            Assert.NotNull(result);
            Assert.Equal("test", result.name);
        }

        [Fact]
        public void GetMeasuringUnit_WhenMeasuringUnitDoesntExist_ShouldReturnNull()
        {
            var measuringUnitService = new MeasuringUnitService();

            var result = measuringUnitService.Get(999); 

            Assert.Null(result);
        }

        [Fact]
        public void GetAllMeasuringUnits_ShouldReturnAllMeasuringUnits()
        {
            var measuringUnitService = new MeasuringUnitService();

            var result = measuringUnitService.GetAll();

            Assert.True(result.Count > 0); 
        }

        [Fact]
        public void UpdateMeasuringUnit_WhenMeasuringUnitIsValid_ShouldUpdateMeasuringUnit()
        {
            var measuringUnitService = new MeasuringUnitService();
            var measuringUnit = new MeasuringUnit { id = 8, name = "UpdatedUnit", abbreviation = "uu" };

            measuringUnitService.Update(measuringUnit);

            var updatedMeasuringUnit = measuringUnitService.Get(8);
            Assert.NotNull(updatedMeasuringUnit);
            Assert.Equal(measuringUnit.name, updatedMeasuringUnit.name);
        }

        [Fact]
        public void UpdateMeasuringUnit_WhenMeasuringUnitIsNull_ShouldThrowException()
        {
            var measuringUnitService = new MeasuringUnitService();

            Assert.Throws<MeasuringUnitServiceUpdateException>(() => measuringUnitService.Update(null));
        }
        [Fact]
        public void UpdateMeasuringUnit_WhenMeasuringUnitDoesntExist_ShouldThrowException()
        {
            var measuringUnitService = new MeasuringUnitService();
            var measuringUnit = new MeasuringUnit { };

            Assert.Throws<MeasuringUnitServiceUpdateException>(() => measuringUnitService.Update(measuringUnit));
        }

        [Fact]
        public void DeleteMeasuringUnit_WhenMeasuringUnitIsValid_ShouldDeleteMeasuringUnit()
        {
            var measuringUnitService = new MeasuringUnitService();

            measuringUnitService.Delete(8);

            var deletedMeasuringUnit = measuringUnitService.Get(8);
            Assert.Null(deletedMeasuringUnit);
        }

        [Fact]
        public void DeleteMeasuringUnit_WhenMeasuringUnitDoesntExist_ShouldThrowException()
        {
            var measuringUnitService = new MeasuringUnitService();

            Assert.Throws<MeasuringUnitServiceDeleteException>(() => measuringUnitService.Delete(999));
        }
    }
}
