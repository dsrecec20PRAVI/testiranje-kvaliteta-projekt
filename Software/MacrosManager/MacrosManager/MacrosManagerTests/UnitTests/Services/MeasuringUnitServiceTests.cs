using System;
using System.Collections.Generic;
using Xunit;
using FakeItEasy;
using DataLayer.Repositories;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using BusinessLayer.Exceptions;

namespace MacrosManagerTests.UnitTests.Services
{
    public class MeasuringUnitServiceTests
    {
        private readonly IMeasuringUnitRepository repository;
        private readonly MeasuringUnitService service;

        public MeasuringUnitServiceTests()
        {
            repository = A.Fake<IMeasuringUnitRepository>();
            service = new MeasuringUnitService(repository);
        }

        [Fact]
        public void GetAll_ReturnsAllMeasuringUnits()
        {
            var expectedUnits = new List<MeasuringUnit>
            {
                new MeasuringUnit { id = 1, name = "Unit1", abbreviation = "U1" },
                new MeasuringUnit { id = 2, name = "Unit2", abbreviation = "U2" }
            };
            A.CallTo(() => repository.GetAll()).Returns(expectedUnits);

            var result = service.GetAll();

            Assert.Equal(expectedUnits.Count, result.Count);
        }

        [Fact]
        public void GetAll_WhenRepositoryThrowsException_ThrowsMeasuringUnitServiceRetrieveException()
        {
            var ex = new MeasuringUnitException("Failed to retrieve all MeasuringUnits.");
            A.CallTo(() => repository.GetAll()).Throws(ex);

            Assert.Throws<MeasuringUnitServiceRetrieveException>(() => service.GetAll());
        }
        [Fact]
        public void GetAll_WhenThrownException_ThrowsMeasuringUnitServiceException()
        {
            var ex = new MeasuringUnitServiceException("Error in MeasuringUnitService.");
            A.CallTo(() => repository.GetAll()).Throws(ex);

            Assert.Throws<MeasuringUnitServiceException>(() => service.GetAll());
        }

        [Fact]
        public void Get_ReturnsMeasuringUnitById()
        {
            var expectedUnit = new MeasuringUnit { id = 1, name = "Unit1", abbreviation = "U1" };
            A.CallTo(() => repository.GetById(A<int>.Ignored)).Returns(expectedUnit);

            var result = service.Get(1);

            Assert.Equal(expectedUnit.id, result.id);
        }

        [Fact]
        public void Get_WhenRepositoryThrowsException_ThrowsMeasuringUnitServiceRetrieveException()
        {
            var ex = new MeasuringUnitException("Failed to retrieve MeasuringUnit by ID.");
            A.CallTo(() => repository.GetById(A<int>.Ignored)).Throws(ex);

            Assert.Throws<MeasuringUnitServiceRetrieveException>(() => service.Get(1));
        }
        [Fact]
        public void Get_WhenThrownException_ThrowsMeasuringUnitServiceException()
        {
            var ex = new MeasuringUnitServiceException("Error in MeasuringUnitService");
            A.CallTo(() => repository.GetById(A<int>.Ignored)).Throws(ex);

            Assert.Throws<MeasuringUnitServiceException>(() => service.Get(1));
        }

        [Fact]
        public void Add_CallsRepositoryAdd()
        {
            var newUnit = new MeasuringUnit { name = "NewUnit", abbreviation = "NU" };

            service.Add(newUnit);

            A.CallTo(() => repository.Add(A<MeasuringUnit>.That.Matches(u => u.name == "NewUnit" && u.abbreviation == "NU"))).MustHaveHappenedOnceExactly();
        }

        [Fact]
        public void Add_WhenRepositoryThrowsException_ThrowsMeasuringUnitServiceInsertException()
        {
            var ex = new MeasuringUnitInsertException("Failed to add MeasuringUnit.");
            A.CallTo(() => repository.Add(A<MeasuringUnit>.Ignored)).Throws(ex);

            Assert.Throws<MeasuringUnitServiceInsertException>(() => service.Add(new MeasuringUnit()));
        }
        [Fact]
        public void Add_WhenThrownException_ThrowsMeasuringUnitServiceException()
        {
            var ex = new MeasuringUnitServiceException("Error in MeasuringUnitService.");
            A.CallTo(() => repository.Add(A<MeasuringUnit>.Ignored)).Throws(ex);

            Assert.Throws<MeasuringUnitServiceException>(() => service.Add(new MeasuringUnit()));
        }

        [Fact]
        public void Update_CallsRepositoryUpdate()
        {
            var unitToUpdate = new MeasuringUnit { id = 1, name = "UpdatedUnit", abbreviation = "UU" };

            service.Update(unitToUpdate);

            A.CallTo(() => repository.Update(A<MeasuringUnit>.That.Matches(u => u.id == 1 && u.name == "UpdatedUnit" && u.abbreviation == "UU"))).MustHaveHappenedOnceExactly();
        }

        [Fact]
        public void Update_WhenRepositoryThrowsException_ThrowsMeasuringUnitServiceUpdateException()
        {
            var ex = new MeasuringUnitUpdateException("Failed to update MeasuringUnit.");
            A.CallTo(() => repository.Update(A<MeasuringUnit>.Ignored)).Throws(ex);

            Assert.Throws<MeasuringUnitServiceUpdateException>(() => service.Update(new MeasuringUnit()));
        }
        [Fact]
        public void Update_WhenThrownException_ThrowsMeasuringUnitServiceException()
        {
            var ex = new MeasuringUnitServiceException("Error in MeasuringUnitService.");
            A.CallTo(() => repository.Update(A<MeasuringUnit>.Ignored)).Throws(ex);

            Assert.Throws<MeasuringUnitServiceException>(() => service.Update(new MeasuringUnit()));
        }

        [Fact]
        public void Delete_CallsRepositoryDelete()
        {
            int idToDelete = 1;

            service.Delete(idToDelete);

            A.CallTo(() => repository.Delete(idToDelete)).MustHaveHappenedOnceExactly();
        }

        [Fact]
        public void Delete_WhenRepositoryThrowsException_ThrowsMeasuringUnitServiceDeleteException()
        {
            var ex = new MeasuringUnitDeleteException("Failed to delete MeasuringUnit.");
            A.CallTo(() => repository.Delete(A<int>.Ignored)).Throws(ex);

            Assert.Throws<MeasuringUnitServiceDeleteException>(() => service.Delete(1));
        }
        [Fact]
        public void Delete_WhenThrownException_ThrowsMeasuringUnitServiceException()
        {
            var ex = new MeasuringUnitServiceException("Error in MeasuringUnitService.");
            A.CallTo(() => repository.Delete(A<int>.Ignored)).Throws(ex);

            Assert.Throws<MeasuringUnitServiceException>(() => service.Delete(1));
        }
    }
}
