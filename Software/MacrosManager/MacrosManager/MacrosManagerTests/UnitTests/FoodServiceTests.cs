using BusinessLayer;
using BusinessLayer.Exceptions;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using EntityLayer.Cash;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests
{
    public class FoodServiceTests
    {
        [Fact]
        public void FoodService_WhenCalled_ReturnsFoodServiceInstance()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();

            // Act
            var foodService = new FoodService();

            // Assert
            Assert.NotNull(foodService);
        }

        [Fact]
        public void GetAllFoodsByFilter_GivenValidFilter_ReturnsListOfFoods()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            var filter = "Beef";

            // Act
            var result = foodService.GetAllFoodsByFilter(filter);
            A.CallTo(() => repo.GetFoodsByFilter(filter)).Returns(new List<Food>());

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetAllFoodsByFilter_GivenErrorInRetrievingFoods_ThrowsFoodServiceRetrieveException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            A.CallTo(() => repo.GetFoodsByFilter("")).Throws(new FoodException("Error retrieving foods."));
            var foodService = new FoodService(repo, cache);

            // Act
            var ex = Assert.Throws<FoodServiceRetrieveException>(() => foodService.GetAllFoodsByFilter(""));
            
            // Assert
            Assert.Equal("Error retrieving foods.", ex.Message);
        }

        [Fact]
        public void GetAllFoodsByFilter_GivenUnexpectedError_ThrowsFoodServiceException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            A.CallTo(() => repo.GetFoodsByFilter("")).Throws(new Exception());
            var foodService = new FoodService(repo, cache);

            // Act
            var ex = Assert.Throws<FoodServiceException>(() => foodService.GetAllFoodsByFilter(""));

            // Assert
            Assert.Equal("An unexpected error occurred in FoodService.", ex.Message);
        }
        [Fact]
        public void GetAll_WhenCalled_ReturnsListOfFoods()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            A.CallTo(() => repo.GetAll()).Returns(new List<Food>());

            // Act
            var result = foodService.GetAll();

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        public void GetAll_GivenErrorInRetrievingFoods_ThrowsFoodServiceRetrieveException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            A.CallTo(() => repo.GetAll()).Throws(new FoodException("Error retrieving foods."));
            var foodService = new FoodService(repo, cache);

            // Act
            var ex = Assert.Throws<FoodServiceRetrieveException>(() => foodService.GetAll());

            // Assert
            Assert.Equal("Error retrieving foods.", ex.Message);
        }
        [Fact]
        public void GetAll_GivenUnexpectedError_ThrowsFoodServiceException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            A.CallTo(() => repo.GetAll()).Throws(new Exception());
            var foodService = new FoodService(repo, cache);

            // Act
            var ex = Assert.Throws<FoodServiceException>(() => foodService.GetAll());

            // Assert
            Assert.Equal("An unexpected error occurred in FoodService.", ex.Message);
        }

        [Fact]
        public void Get_GivenValidId_ReturnsFood()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            var id = 1;
            A.CallTo(() => repo.GetById(id)).Returns(new Food());

            // Act
            var result = foodService.Get(id);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        public void Get_GivenErrorInRetrievingFoods_ThrowsFoodServiceRetrieveException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            A.CallTo(() => repo.GetById(1)).Throws(new FoodException("Error retrieving foods."));
            var foodService = new FoodService(repo, cache);

            // Act
            var ex = Assert.Throws<FoodServiceRetrieveException>(() => foodService.Get(1));

            // Assert
            Assert.Equal("Error retrieving foods.", ex.Message);
        }
        [Fact]
        public void Get_GivenUnexpectedError_ThrowsFoodServiceException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            A.CallTo(() => repo.GetById(1)).Throws(new Exception());
            var foodService = new FoodService(repo, cache);

            // Act
            var ex = Assert.Throws<FoodServiceException>(() => foodService.Get(1));

            // Assert
            Assert.Equal("An unexpected error occurred in FoodService.", ex.Message);
        }

        [Fact]
        public void Add_GivenFoodAlreadyExists_ThrowsFoodServiceInsertException()
        {

           // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            var food = new Food { name = "Beef" };
            var exFood = new Exception();
            A.CallTo(() => repo.Add(food)).Throws(new FoodInsertException("Failed to add food.", exFood));
            A.CallTo(() => repo.Exists(food.name)).Returns(true);

            // Act
            var ex = Assert.Throws<FoodServiceInsertException>(() => foodService.Add(food));

            // Assert
            Assert.Equal("Error adding food.", ex.Message);
        }
        [Fact]
        public void Add_GivenUnexpectedError_ThrowsFoodServiceException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            var food = new Food { name = "Beef" };
            var exFood = new Exception();
            A.CallTo(() => repo.Add(food)).Throws(new Exception());
            A.CallTo(() => repo.Exists(food.name)).Returns(false);

            // Act
            var ex = Assert.Throws<FoodServiceException>(() => foodService.Add(food));

            // Assert
            Assert.Equal("An unexpected error occurred in FoodService.", ex.Message);
        }
        [Fact]
        public void Update_GivenFoodDoesExist_UpdatesFood()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            var food = new Food { id = 1, name = "Beef" };
            A.CallTo(() => repo.GetById(food.id)).Returns(food);

            // Act
            foodService.Update(food);

            // Assert
            A.CallTo(() => repo.Update(food)).MustHaveHappened();
        }
        [Fact]
        public void Update_GivenErrorUpdatingFood_ThrowsFoodServiceUpdateException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            var food = new Food { id = 1, name = "Beef" };
            var exFood = new Exception();
            A.CallTo(() => repo.GetById(food.id)).Returns(food);
            A.CallTo(() => repo.Update(food)).Throws(new FoodUpdateException("Failed to update food.", exFood));

            // Act
            var ex = Assert.Throws<FoodServiceUpdateException>(() => foodService.Update(food));

            // Assert
            Assert.Equal("Error updating food.", ex.Message);
        }
        [Fact]
        public void Update_GivenUnexpectedError_ThrowsFoodServiceException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            var food = new Food { id = 1, name = "Beef" };
            var exFood = new Exception();
            A.CallTo(() => repo.GetById(food.id)).Returns(food);
            A.CallTo(() => repo.Update(food)).Throws(new Exception());

            // Act
            var ex = Assert.Throws<FoodServiceException>(() => foodService.Update(food));

            // Assert
            Assert.Equal("An unexpected error occurred in FoodService.", ex.Message);
        }
        [Fact]
        public void Delete_GivenFoodExists_DeletesFood()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            var id = 1;
            var food = new Food { id = id, name = "Beef" };
            A.CallTo(() => repo.GetById(id)).Returns(food);

            // Act
            foodService.Delete(id);

            // Assert
            A.CallTo(() => repo.Delete(id)).MustHaveHappened();
        }
        [Fact]
        public void Delete_GivenErrorDeleteFood_ThrowsFoodServiceDeleteException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            var id = 1;
            var food = new Food { id = id, name = "Beef" };
            var exFood = new Exception();
            A.CallTo(() => repo.GetById(id)).Returns(food);
            A.CallTo(() => repo.Delete(id)).Throws(new FoodDeleteException("Failed to delete food.", exFood));

            // Act
            var ex = Assert.Throws<FoodServiceDeleteException>(() => foodService.Delete(id));

            // Assert
            Assert.Equal("Error deleting food.", ex.Message);
        }
        [Fact]
        public void Delete_GivenUnexpectedError_ThrowsFoodServiceException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            var id = 1;
            var food = new Food { id = id, name = "Beef" };
            var exFood = new Exception();
            A.CallTo(() => repo.GetById(id)).Returns(food);
            A.CallTo(() => repo.Delete(id)).Throws(new Exception());

            // Act
            var ex = Assert.Throws<FoodServiceException>(() => foodService.Delete(id));

            // Assert
            Assert.Equal("An unexpected error occurred in FoodService.", ex.Message);
        }
        [Fact]
        public void Exists_GivenFoodNameExists_ReturnsTrue()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foodService = new FoodService(repo, cache);
            var name = "Beef";
            A.CallTo(() => repo.Exists(name)).Returns(true);

            // Act
            var result = foodService.Exists(name);

            // Assert
            Assert.True(result);
        }
        [Fact]
        public void Exists_GivenErrorDeletingFood_ThrowsFoodServiceDeleteException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            A.CallTo(() => repo.Exists("Beef")).Throws(new FoodException("Error deleting food."));
            var foodService = new FoodService(repo, cache);

            // Act
            var ex = Assert.Throws<FoodServiceDeleteException>(() => foodService.Exists("Beef"));

            // Assert
            Assert.Equal("Error deleting food.", ex.Message);
        }
        [Fact]
        public void Exists_GivenUnexpectedError_ThrowsFoodServiceException()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            A.CallTo(() => repo.Exists("Beef")).Throws(new Exception());
            var foodService = new FoodService(repo, cache);

            // Act
            var ex = Assert.Throws<FoodServiceException>(() => foodService.Exists("Beef"));

            // Assert
            Assert.Equal("An unexpected error occurred in FoodService.", ex.Message);
        }
        [Fact]
        public void GetFirstEntryOfCachedFood_GivenCachedFoodsExist_ReturnsListOfFoods()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var food = new Food { id = 1, name = "Beef" };
            A.CallTo(() => cache.TryGetCachedData(out food)).Returns(true);
            var foodService = new FoodService(repo, cache);

            // Act
            var result = foodService.GetFirstEntryOfCachedFood();

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        public void GetFirstEntryOfCachedFood_GivenNoCachedFoods_ReturnsListOfFoodsAndCachesThem()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foods = new List<Food> { new Food { id = 1, name = "Beef" } };
            A.CallTo(() => repo.GetAll()).Returns(foods);
            var foodService = new FoodService(repo, cache);

            // Act
            var result = foodService.GetFirstEntryOfCachedFood();

            // Assert
            Assert.NotNull(result);
            A.CallTo(() => cache.AddItems(foods)).MustHaveHappened();
        }
        [Fact]
        public void CacheFoods_GivenListOfFoodsExists_CachesFoods()
        {
            // Arrange
            var repo = A.Fake<IFoodRepository>();
            var cache = A.Fake<ICacheable<Food>>();
            var foods = new List<Food> { new Food { id = 1, name = "Beef" } };
            var foodService = new FoodService(repo, cache);

            // Act
            foodService.CacheFoods(foods);

            // Assert
            A.CallTo(() => cache.AddItem(foods[0])).MustHaveHappened();
        }
    }
}
