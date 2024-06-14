using BusinessLayer;
using DataLayer;
using DataLayer.Exceptions;
using MacrosManagerTests.DatabaseHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.IntegrationTests
{
    public class FoodServiceTests
    {
        public FoodServiceTests()
        {
            FoodDatabaseHelper.ResetDatabase();
        }

        [Fact]
        public void GetAllFoodsByFilter_GivenValidFilterString_ReturnsFoods()
        {
            // Arrange
            var foodService = new FoodService();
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
        public void GetAllFoodsByFilter_GivenInvalidFilterString_ThrowsFoodException()
        {
            // Arrange
            var foodService = new FoodService();
            var filter = "InvalidFilter";

            // Act
            foodService.GetAllFoodsByFilter(filter);

            // Assert
            Assert.Throws<FoodException>();
        }
        [Fact]
        public void GetAll_GivenFoodExists_ReturnsFoods()
        {
            // Arrange
            var foodService = new FoodService();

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
    }
}
