using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using FakeItEasy;
using MacrosManagerTests.DatabaseManagers;
using MacrosManagerUnitTests.DatabaseHelpers;
using System;
using Xunit;

namespace MacrosManagerUnitTests.IntegrationTests
{
    public class UserFavoritesServiceTests
    {
        public UserFavoritesServiceTests()
        {
            FoodDatabaseManager.Clear();
            FoodDatabaseManager.AddMockData();
        }

        [Fact]
        public void GetUserFavorite_GivenUserFavoriteIsNullWhenUserNotExists_ThrowsException()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();

            // Act
            Action result = () => userFavoritesService.GetUserFavorite(1, 1);

            // Assert
            Assert.Throws<UserFavoriteException>(result);
        }

        [Fact]
        public void GetUserFavorite_GivenUserFavoriteIsNullWhenFoodNotExists_ThrowsException()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();

            // Act
            Action result = () => userFavoritesService.GetUserFavorite(13, 6);

            // Assert
            Assert.Throws<UserFavoriteException>(result);
        }

        [Fact]
        public void GetUserFavorite_GivenUserFavoriteIsNotNullWhenBothExist_ReturnsUserFavorite()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();

            // Act
            var result = userFavoritesService.GetUserFavorite(13, 1);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetUserFavorites_GivenUserFavoritesAreNullWhenUserNotExists_ReturnsNull()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();

            // Act
            var result = userFavoritesService.GetUserFavorites(1);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetUserFavorites_GivenUserFavoritesAreNullWhenUserExists_ReturnsNull()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();

            // Act
            var result = userFavoritesService.GetUserFavorites(18);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetUserFavorites_GivenUserFavoritesAreNotNullWhenUserExists_ReturnsUserFavorites()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();

            // Act
            var result = userFavoritesService.GetUserFavorites(13);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void AddUserFavorite_GivenUserFavoriteExists_ThrowsInvalidOperationException()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite
            {
                idUser = 13,
                idFood = 1,
                dateAdded = DateTime.Now
            };

            // Act
            Action testCode = () => userFavoritesService.AddUserFavorite(userFavorite);

            // Assert
            Assert.Throws<InvalidOperationException>(testCode);
        }

        [Fact]
        public void AddUserFavorite_GivenUserFavoriteNotExists_AddUserFavorite()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite
            {
                idUser = 18,
                idFood = 5,
                dateAdded = DateTime.Now
            };

            // Act
            userFavoritesService.AddUserFavorite(userFavorite);

            // Assert
            Assert.NotNull(userFavoritesService.GetUserFavorite(userFavorite.idUser, userFavorite.idFood));
        }

        [Fact]
        public void UpdateUserFavorite_GivenUserFavoriteExists_UpdateUserFavoriteDate()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite
            {
                idUser = 13,
                idFood = 1,
                dateAdded = DateTime.Now
            };

            // Act
            userFavoritesService.UpdateUserFavorite(userFavorite);
            var result = userFavoritesService.GetUserFavorite(userFavorite.idUser, userFavorite.idFood);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.NotNull(result);
                Assert.Equal(userFavorite.dateAdded.Value.Date, result.dateAdded.Value.Date);
            });
        }

        [Fact]
        public void UpdateUserFavorite_GivenUserFavoriteNotExists_ThrowsUserFavoriteUpdateException()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite()
            {
                idUser = 26,
                idFood = 5,
                dateAdded = DateTime.Now
            };

            // Act
            Action result = () => userFavoritesService.UpdateUserFavorite(userFavorite);

            // Assert
            Assert.Throws<UserFavoriteUpdateException>(result);
        }

        [Fact]
        public void RemoveUserFavorite_GivenUserFavoriteExists_RemoveUserFavorite()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite
            {
                idUser = 13,
                idFood = 1,
                dateAdded = DateTime.Now
            };

            // Act
            Action result = () => userFavoritesService.RemoveUserFavorite(userFavorite);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        public void RemoveUserFavorite_GivenUserFavoriteNotExists_ThrowsException()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite();
            userFavorite.idUser = 26;

            // Act
            Action result = () => userFavoritesService.RemoveUserFavorite(userFavorite);

            // Assert
            Assert.Throws<UserFavoriteDeleteException>(result);
        }

        [Fact]
        public void RemoveUserFavorite_GivenUserNotExists_ThrowsException()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite();
            userFavorite.idUser = 1;

            // Act
            Action result = () => userFavoritesService.RemoveUserFavorite(userFavorite);

            // Assert
            Assert.Throws<UserFavoriteDeleteException>(result);
        }

        [Fact]
        public void RemoveAllUserFavorite_GivenUserExists_RemoveAllUserFavorites()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite();
            userFavorite.idUser = 13;

            // Act
            Action result = () => userFavoritesService.RemoveAllUserFavorites(userFavorite);

            // Assert
            Assert.Null(userFavoritesService.GetUserFavorites(userFavorite.idUser));
        }

        [Fact]
        public void RemoveAllUserFavorite_GivenUserNotExists_ThrowsException()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite();
            userFavorite.idUser = 1;

            // Act
            Action result = () => userFavoritesService.RemoveAllUserFavorites(userFavorite);


            // Assert
            Assert.Throws<UserFavoriteDeleteException>(result);
        }

    }
}
