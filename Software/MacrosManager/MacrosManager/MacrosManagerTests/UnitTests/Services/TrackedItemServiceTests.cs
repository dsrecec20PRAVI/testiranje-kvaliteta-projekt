using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using DataLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests.Services
{
    public class TrackedItemServiceTests
    {
        private readonly ITrackedItemRepository fakeRepository;
        private readonly TrackedItemService service;

        public TrackedItemServiceTests()
        {
            fakeRepository = A.Fake<ITrackedItemRepository>();
            service = new TrackedItemService(fakeRepository);
        }

        [Fact]
        public void TrackedItemService_WhenInitializedWithRepository_CreatesInstance()
        {
            var service = new TrackedItemService();

            Assert.NotNull(service);
        }

        [Fact]
        public void GetAll_ReturnsAllItems()
        {
            A.CallTo(() => fakeRepository.GetAll()).Returns(new List<TrackedItem> {
                new TrackedItem { id = 1, name = "Item 1" },
                new TrackedItem { id = 2, name = "Item 2" }
            });

            var items = service.GetAll();

            Assert.Equal(2, items.Count);
        }
        

        [Fact]
        public void Get_GivenId_ReturnsItem()
        {
            var expectedItem = new TrackedItem { id = 1, name = "Item 1" };
            A.CallTo(() => fakeRepository.GetById(1)).Returns(expectedItem);

            var item = service.Get(1);

            Assert.Equal(expectedItem, item);
        }

        [Fact]
        public void Add_GivenNewItem_SuccessfullyAddsNewItem()
        {
            var newItem = new TrackedItem { name = "New Item" };

            service.Add(newItem);

            A.CallTo(() => fakeRepository.Add(newItem)).MustHaveHappened();
        }

        [Fact]
        public void Update_GivenItem_SuccessfullyUpdatesItem()
        {
            var updatedItem = new TrackedItem { id = 1, name = "Updated Item" };

            service.Update(updatedItem);

            A.CallTo(() => fakeRepository.Update(updatedItem)).MustHaveHappened();
        }

        [Fact]
        public void Delete_GivenId_DeleteItem()
        {
            service.Delete(1);

            A.CallTo(() => fakeRepository.Delete(1)).MustHaveHappened();
        }

        [Fact]
        public void GetAll_WhenRepositoryThrowsException_ThrowsServiceException()
        {
            var newItem = new TrackedItem { name = "New Item" };
            A.CallTo(() => fakeRepository.GetAll()).Throws(new TrackedItemException("Test exception"));

            Assert.Throws<TrackedItemServiceRetrieveException>(() => service.GetAll());
        }
        [Fact]
        public void GetAll_WhenUnexpectedException_ThrowsServiceException()
        {
            A.CallTo(() => fakeRepository.GetAll()).Throws(new Exception("Test exception"));

            Assert.Throws<TrackedItemServiceException>(() => service.GetAll());
        }

        [Fact]
        public void Get_WhenRepositoryThrowsException_ThrowsServiceException()
        {
            A.CallTo(() => fakeRepository.GetById(A<int>.Ignored)).Throws(new TrackedItemException("Test exception"));

            Assert.Throws<TrackedItemServiceRetrieveException>(() => service.Get(1));
        }
        [Fact]
        public void Get_WhenUnexpectedException_ThrowsServiceException()
        {
            A.CallTo(() => fakeRepository.GetById(A<int>.Ignored)).Throws(new Exception("Test exception"));

            Assert.Throws<TrackedItemServiceException>(() => service.Get(1));
        }

        [Fact]
        public void Add_WhenRepositoryThrowsException_ThrowsServiceException()
        {
            var newItem = new TrackedItem { name = "New Item" };
            var ex = new Exception();
            A.CallTo(() => fakeRepository.Add(A<TrackedItem>.Ignored)).Throws(new TrackedItemInsertException("Test exception", ex));

            Assert.Throws<TrackedItemServiceInsertException>(() => service.Add(newItem));
        }
        [Fact]
        public void Add_WhenUnexpectedException_ThrowsServiceException()
        {
            var newItem = new TrackedItem { name = "New Item" };
            A.CallTo(() => fakeRepository.Add(A<TrackedItem>.Ignored)).Throws(new Exception("Test exception"));

            Assert.Throws<TrackedItemServiceException>(() => service.Add(newItem));
        }

        [Fact]
        public void Update_WhenRepositoryThrowsException_ThrowsServiceException()
        {
            var updatedItem = new TrackedItem();
            A.CallTo(() => fakeRepository.Update(updatedItem)).Throws(new TrackedItemUpdateException("Test exception"));

            // Act & Assert
            Assert.Throws<TrackedItemServiceUpdateException>(() => service.Update(updatedItem));
        }
        [Fact]
        public void Update_WhenUnexpectedException_ThrowsServiceException()
        {
            var updatedItem = new TrackedItem();
            A.CallTo(() => fakeRepository.Update(updatedItem)).Throws(new Exception("Test exception"));

            // Act & Assert
            Assert.Throws<TrackedItemServiceException>(() => service.Update(updatedItem));
        }

        [Fact]
        public void Delete_WhenRepositoryThrowsException_ThrowsServiceException()
        {
            A.CallTo(() => fakeRepository.Delete(A<int>.Ignored)).Throws(new TrackedItemDeleteException("Test exception"));

            Assert.Throws<TrackedItemServiceDeleteException>(() => service.Delete(1));
        }
        [Fact]
        public void Delete_WhenUnexpectedException_ThrowsServiceException()
        {
            A.CallTo(() => fakeRepository.Delete(A<int>.Ignored)).Throws(new Exception("Test exception"));

            Assert.Throws<TrackedItemServiceException>(() => service.Delete(1));
        }

    }
}
