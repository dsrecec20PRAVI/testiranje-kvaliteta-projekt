using MacrosManagerIntegrationTests.DatabaseManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer.Services;
using Xunit;
using DataLayer;
using BusinessLayer.Exceptions;

namespace MacrosManagerIntegrationTests.IntegrationTests
{
    public class TrackedItemServiceTests
    {
        public TrackedItemServiceTests()
        {
            TrackedItemDatabaseManager.Instance.Clear();
            TrackedItemDatabaseManager.Instance.AddMockData();
        }

        [Fact]
        public void AddTrackedItem_WhenTrackedItemIsValid_ShouldAddTrackedItem()
        {
            var trackedItemService = new TrackedItemService();
            var trackedItem = new TrackedItem { name="addedItem", color="FFFFFF", idMeasuringUnit=1};

            trackedItemService.Add(trackedItem);

            var addedTrackedItem = trackedItemService.Get(8);
            Assert.NotNull(addedTrackedItem);
            Assert.Equal(trackedItem.name, addedTrackedItem.name);
        }
        [Fact]
        public void AddTrackedItem_WhenTrackedItemIsNotValid_ShouldThrowException()
        {
            var trackedItemService = new TrackedItemService();
            var trackedItem = new TrackedItem { };

            Assert.Throws<TrackedItemServiceInsertException>(() => trackedItemService.Add(trackedItem));
        }
        [Fact]
        public void GetTrackedItem_WhenTrackedItemExists_ShouldReturnTrackedItem()
        {
            var trackedItemService = new TrackedItemService();

            var result  = trackedItemService.Get(7);

            Assert.NotNull(result);
            Assert.Equal("test", result.name);
        }
        [Fact]
        public void GetTrackedItem_WhenTrackedItemDoesntExist_ShouldReturnNull()
        {
            var trackedItemService = new TrackedItemService();

            var result = trackedItemService.Get(10);

            Assert.Null(result);
        }
        [Fact]
        public void GetAllTrackedItems_ShouldReturnAllTrackedItems()
        {
            var trackedItemService = new TrackedItemService();

            var result = trackedItemService.GetAll();

            Assert.Equal(7, result.Count);
        }
        [Fact]
        public void UpdateTrackedItem_WhenTrackedItemIsValid_ShouldUpdateTrackedItem()
        {
            var trackedItemService = new TrackedItemService();
            var trackedItem = new TrackedItem { id=7, name = "test", color = "000000", idMeasuringUnit = 1 };

            trackedItemService.Update(trackedItem);

            var updatedTrackedItem = trackedItemService.Get(7);
            Assert.NotNull(updatedTrackedItem);
            Assert.Equal(trackedItem.color, updatedTrackedItem.color);
        }
        [Fact]
        public void UpdateTrackedItem_WhenTrackedItemIsNull_ShouldThrowException()
        {
            var trackedItemService = new TrackedItemService();

            Assert.Throws<TrackedItemServiceUpdateException>(() => trackedItemService.Update(null));
        }
        [Fact]
        public void UpdateTrackedItem_WhenTrackedItemIsNotValid_ShouldThrowException()
        {
            var trackedItemService = new TrackedItemService();
            var trackedItem = new TrackedItem { };

            Assert.Throws<TrackedItemServiceUpdateException>(() => trackedItemService.Update(trackedItem));
        }
        [Fact]
        public void DeleteTrackedItem_WhenTrackedItemIsValid_ShouldDeleteTrackedItem()
        {
            var trackedItemService = new TrackedItemService();

            trackedItemService.Delete(7);

            var deletedTrackedItem = trackedItemService.Get(7);
            Assert.Null(deletedTrackedItem);
        }
        [Fact]
        public void DeleteTrackedItem_WhenTrackedItemDoesntExist_ShouldThrowException()
        {
            var trackedItemService = new TrackedItemService();

            Assert.Throws<TrackedItemServiceDeleteException>(() => trackedItemService.Delete(10));
        }
    }
}
