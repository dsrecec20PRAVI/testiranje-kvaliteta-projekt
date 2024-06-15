using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using FakeItEasy;
using MacrosManagerIntegrationTests.DatabaseHelpers;
using MacrosManagerIntegrationTests.DatabaseManagers;
using System;
using Xunit;

namespace MacrosManagerIntegrationTests.IntegrationTests
{
    public class UserFavoritesServiceTests
    {
        public UserFavoritesServiceTests()
        {
            UserFavoritesServiceDatabaseManager.Instance.Clear();
            UserFavoritesServiceDatabaseManager.Instance.AddMockData();
        }

        private UserFavoritesService InitializeUserFavoritesService()
        {
            var userFavoritesService = new UserFavoritesService();
            return userFavoritesService;
        }

        [Fact]
        public void GetUserFavorite_GivenUserFavoriteIsNotNullWhenUserNotExists_ReturnsUserFavorite()
        {
            // Arrange
            var userFavoritesService = InitializeUserFavoritesService();
            var userFavorite = new UserFavorite
            {
                idUser = 18,
                idFood = 5,
                dateAdded = DateTime.Now
            };

            // Act
            var addedUserFavorite = userFavoritesService.GetUserFavorite(userFavorite.idUser, userFavorite.idFood);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.NotNull(addedUserFavorite);
                Assert.Equal(18, addedUserFavorite.idUser);
            });
        }

        [Fact]
        public void GetUserFavorite_GivenUserFavoriteIsNull_ThrowsUserFavoriteException()
        {
            // Arrange
            var userFavoritesService = InitializeUserFavoritesService();

            // Act
            Action result = () => userFavoritesService.GetUserFavorite(1, 6);

            // Assert
            Assert.Throws<UserFavoriteException>(result);
        }

        [Fact]
        public void GetUserFavorite_GivenUserFavoriteIsNotNull_ReturnsUserFavorite()
        {
            // Arrange
            var userFavoritesService = InitializeUserFavoritesService();

            // Act
            var result = userFavoritesService.GetUserFavorite(13, 1);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.NotNull(result);
                Assert.Equal(13, result.idUser);
            });
        }

        [Fact]
        public void GetUserFavorites_GivenUserFavoritesAreNullWhenUserNotExists_ReturnsNull()
        {
            // Arrange
            var userFavoritesService = InitializeUserFavoritesService();

            // Act
            var result = userFavoritesService.GetUserFavorites(1);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetUserFavorites_GivenUserFavoritesAreNullWhenUserExists_ReturnsNull()
        {
            // Arrange
            var userFavoritesService = InitializeUserFavoritesService();

            // Act
            var result = userFavoritesService.GetUserFavorites(20);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetUserFavorites_GivenUserFavoritesAreNotNullWhenUserExists_ReturnsUserFavorites()
        {
            // Arrange
            var userFavoritesService = InitializeUserFavoritesService();

            // Act
            var result = userFavoritesService.GetUserFavorites(13);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void AddUserFavorite_GivenUserFavoriteExists_ThrowsInvalidOperationException()
        {
            // Arrange
            var userFavoritesService = InitializeUserFavoritesService();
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
            var userFavoritesService = InitializeUserFavoritesService();
            var userFavorite = new UserFavorite
            {
                idUser = 27,
                idFood = 3,
                dateAdded = DateTime.Now
            };

            // Act
            userFavoritesService.AddUserFavorite(userFavorite);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.NotNull(userFavoritesService.GetUserFavorite(userFavorite.idUser, userFavorite.idFood));
                Assert.Equal(27, userFavorite.idUser);
            });

        }

        [Fact]
        public void UpdateUserFavorite_GivenUserFavoriteExists_UpdateUserFavoriteDate()
        {
            // Arrange
            var userFavoritesService = InitializeUserFavoritesService();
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
            var userFavoritesService = InitializeUserFavoritesService();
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
            var userFavoritesService = InitializeUserFavoritesService();
            var userFavorite = new UserFavorite
            {
                idUser = 18,
                idFood = 5,
                dateAdded = DateTime.Now
            };

            // Act
            userFavoritesService.RemoveUserFavorite(userFavorite);
            var result = userFavoritesService.GetUserFavorites(userFavorite.idUser);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        public void RemoveUserFavorite_GivenUserFavoriteNotExists_ThrowsUserFavoriteDeleteException()
        {
            // Arrange
            var userFavoritesService = InitializeUserFavoritesService();
            var userFavorite = new UserFavorite();
            userFavorite.idUser = 26;

            // Act
            Action result = () => userFavoritesService.RemoveUserFavorite(userFavorite);

            // Assert
            Assert.Throws<UserFavoriteDeleteException>(result);
        }

        [Fact]
        public void RemoveUserFavorite_GivenUserNotExists_ThrowsUserFavoriteDeleteException()
        {
            // Arrange
            var userFavoritesService = InitializeUserFavoritesService();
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
            var userFavoritesService = InitializeUserFavoritesService();
            var userFavorite = new UserFavorite();
            userFavorite.idUser = 18;
            userFavorite.idFood = 5;

            // Act
            userFavoritesService.RemoveAllUserFavorites(userFavorite);
            var result = userFavoritesService.GetUserFavorites(userFavorite.idUser);

            // Assert
            Assert.Null(result);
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
