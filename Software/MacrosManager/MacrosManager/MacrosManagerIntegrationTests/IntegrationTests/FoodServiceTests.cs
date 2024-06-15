using BusinessLayer;
using DataLayer;
using DataLayer.Exceptions;
using MacrosManagerIntegrationTests.DatabaseHelpers;
using MacrosManagerIntegrationTests.DatabaseManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.ApplicationModel.VoiceCommands;
using Xunit;

namespace MacrosManagerIntegrationTests.IntegrationTests
{
    public class FoodServiceTests
    {
        public FoodServiceTests()
        {
            FoodDatabaseManager.Instance.Clear();
            FoodDatabaseManager.Instance.AddMockData();
        }

        private FoodService InitializeFoodService()
        {
            var foodService = new FoodService();
            return foodService;
        }

        [Fact]
        public void GetAllFoodsByFilter_GivenValidFilterString_ReturnsFoods()
        {
            // Arrange
            var foodService = InitializeFoodService();
            var filter = "Beef";

            // Act
            var foods = foodService.GetAllFoodsByFilter(filter);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.NotNull(foods);
                Assert.NotEmpty(foods);
                Assert.Single(foods);
            });
        }
        [Fact]
        public void GetAll_GivenFoodExists_ReturnsFoods()
        {
            // Arrange
            var foodService = InitializeFoodService();

            // Act
            var foods = foodService.GetAll();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.NotNull(foods);
                Assert.NotEmpty(foods);
                Assert.Equal(foods.Count, foodService.GetAll().Count);
            });
        }

        [Fact]
        public void Get_GivenValidId_ReturnsFood()
        {
            // Arrange
            var foodService = InitializeFoodService();
            var foodId = 16;

            // Act
            var food = foodService.Get(foodId);

            // Assert
            Assert.NotNull(food);
        }
        [Fact]
        public void Add_GivenFoodNotExists_AddsFood()
        {
            // Arrange
            var foodService = InitializeFoodService();
            var food = new Food
            {
                id = 17,
                name = "Test",
                isLiquid = false,
                isverified = true,
                description = "Test"
            };

            // Act
            foodService.Add(food);
            var gottenFood = foodService.Get(food.id);

            // Assert
            Assert.NotNull(gottenFood);
        }
        [Fact]
        public void Update_GivenFoodExists_UpdatesFood()
        {
            // Arrange
            var foodService = InitializeFoodService();
            var food = new Food
            {
                id = 16,
                name = "Test",
                isLiquid = false,
                isverified = true,
                description = "Test"
            };

            // Act
            foodService.Update(food);
            var gottenFood = foodService.Get(food.id);

            // Assert
            Assert.NotNull(gottenFood);
        }
        [Fact]
        public void Delete_GivenFoodExists_DeletesFood()
        {
            // Arrange
            var foodService = InitializeFoodService();
            var foodId = 16;

            // Act
            foodService.Delete(foodId);
            var gottenFood = foodService.Get(foodId);

            // Assert
            Assert.Null(gottenFood);
        }
        [Fact]
        public void Exists_GivenFoodExists_ReturnsTrue()
        {
            // Arrange
            var foodService = InitializeFoodService();
            var foodName = "Test";

            // Act
            var exists = foodService.Exists(foodName);

            // Assert
            Assert.True(exists);
        }
        [Fact]
        public void GetFirstEntryOfCachedFood_GivenFoodExists_ReturnsFood()
        {
            // Arrange
            var foodService = InitializeFoodService();

            // Act
            var food = foodService.GetFirstEntryOfCachedFood();

            // Assert
            Assert.Equal(1, food.First().id);

        }
        [Fact]
        public void GetFirstEntryOfCachedFood_GivenFoodNotExists_CachesFood()
        {
            // Arrange
            var foodService = new FoodService();

            // Act
            var food = foodService.GetFirstEntryOfCachedFood();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.IsType<List<Food>>(food);
            });
        }
        [Fact]
        public void CacheFoods_GivenListOfFoods_CachesFoods()
        {
            // Arrange
            var foodService = InitializeFoodService();
            var foods = new List<Food>
            {
                new Food
                {
                    id = 17,
                    name = "Cache",
                    isLiquid = false,
                    isverified = true,
                    description = "Cache"
                }
            };

            // Act
            foodService.CacheFoods(foods);
            var food = foodService.GetFirstEntryOfCachedFood();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.NotNull(food);
                Assert.NotEmpty(food);
                Assert.IsType<List<Food>>(food);
            });
        }
    }
}
