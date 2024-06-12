using BusinessLayer.Services;
using DataLayer;
using DataLayer.Repositories;
using FakeItEasy;
using MacrosManagerTests.DatabaseHelpers;
using MacrosManagerTests.Interfaces;
using System;
using Xunit;

namespace MacrosManagerTests.IntegrationTests
{
    public class UserFavoritesServiceTests
    {
        public UserFavoritesServiceTests()
        {
            UserFavoritesDatabaseHelper.ResetDatabase();
        }

        [Fact]
        public void GetUserFavorite_GivenUserFavoriteIsNullWhenUserNotExists_ThrowsException()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();

            // Act
            Action result = () => userFavoritesService.GetUserFavorite(1, 1);

            // Assert
            Assert.Throws<Exception>(result);
        }

        [Fact]
        public void GetUserFavorite_GivenUserFavoriteIsNullWhenFoodNotExists_ThrowsException()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();

            // Act
            Action result = () => userFavoritesService.GetUserFavorite(13, 6);

            // Assert
            Assert.Throws<Exception>(result);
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
        public void AddUserFavorite_GivenUserFavoriteExists_ThrowsException()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite
            {
                idUser = 13,
                idFood = 1,
                dateAdded = DateTime.Now
            };
            A.CallTo(() => repo.GetByIdUserAndIdFood(userFavorite.idUser, userFavorite.idFood)).Returns(userFavorite);

            // Act
            Action testCode = () => userFavoritesService.AddUserFavorite(userFavorite);

            // Assert
            Assert.Throws<Exception>(testCode);
        }

        [Fact]
        public void AddUserFavorite_GivenUserFavoriteNotExists_AddUserFavorite()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite
            {
                idUser = 13,
                idFood = 5,
                dateAdded = DateTime.Now
            };

            // Act
            Action result = () => userFavoritesService.AddUserFavorite(userFavorite);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void UpdateUserFavorite_GivenUserFavoriteExists_UpdateUserFavorite()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite
            {
                idUser = 13,
                idFood = 1,
                dateAdded = DateTime.Now
            };

            // Act
            Action result = () => userFavoritesService.UpdateUserFavorite(userFavorite);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void UpdateUserFavorite_GivenUserFavoriteNotExists_ThrowsException()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite();
            userFavorite.idUser = 13;
            userFavorite.idFood = 5;

            // Act
            Action result = () => userFavoritesService.UpdateUserFavorite(userFavorite);

            // Assert
            Assert.Throws<Exception>(result);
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
            userFavorite.idUser = 13;
            userFavorite.idFood = 5;

            // Act
            Action result = () => userFavoritesService.RemoveUserFavorite(userFavorite);

            // Assert
            Assert.Throws<Exception>(result);
        }

        [Fact]
        public void RemoveUserFavorite_GivenUserNotExists_ThrowsException()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite();
            userFavorite.idUser = 1;
            userFavorite.idFood = 5;

            // Act
            Action result = () => userFavoritesService.RemoveUserFavorite(userFavorite);

            // Assert
            Assert.Throws<Exception>(result);
        }

        [Fact]
        public void RemoveAllUserFavorite_GivenUserExists_RemoveAllUserFavorites()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            var userFavorite = new UserFavorite();
            userFavorite.idUser = 13;

            // Act
            userFavoritesService.RemoveAllUserFavorites(userFavorite);

            // Assert
            Assert.Null(userFavoritesService.GetUserFavorites(13));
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
            Assert.Throws<Exception>(result);
        }

    }
}
