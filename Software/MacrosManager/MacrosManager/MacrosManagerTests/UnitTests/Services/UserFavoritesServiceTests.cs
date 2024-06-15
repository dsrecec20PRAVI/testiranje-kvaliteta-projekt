using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests.Services
{
    public class UserFavoritesServiceTests
    {

        [Fact]
        public void UserFavoritesService_WhenUserFavoritesServiceIsCreated_CreatesUserFavoritesService()
        {
            // Arrange
            var userFavoritesService = new UserFavoritesService();
            // Act
            // Assert
            Assert.NotNull(userFavoritesService);
        }

        [Fact]
        public void GetUserFavorite_WhenUserFavoriteDoesNotExist_ThrowsUserFavoriteException()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorite = userFavoriteService.GetUserFavorite(1, 1);
            A.CallTo(() => repo.GetByIdUserAndIdFood(1, 1)).Returns(null);

            // Act
            Action result = () => userFavoriteService.GetUserFavorite(1, 1);

            // Assert
            Assert.Throws<UserFavoriteException>(result);
        }

        [Fact]
        public void GetUserFavorite_WhenUserFavoriteExists_ReturnsUserFavorite()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorite = new UserFavorite { idUser = 1, idFood = 1 };
            A.CallTo(() => repo.GetByIdUserAndIdFood(1, 1)).Returns(userFavorite);

            // Act
            var result = userFavoriteService.GetUserFavorite(1, 1);

            // Assert
            Assert.Equal(userFavorite, result);
        }

        [Fact]
        public void GetUserFavorites_WhenUserFavoritesDoNotExist_ReturnsNull()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorites = new List<UserFavorite>();
            A.CallTo(() => repo.GetListById(1)).Returns(userFavorites);

            // Act
            var result = userFavoriteService.GetUserFavorites(1);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        public void GetUserFavorites_WhenUserFavoritesExist_ReturnsUserFavorites()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorites = new List<UserFavorite> { new UserFavorite { idUser = 1, idFood = 1 } };
            A.CallTo(() => repo.GetListById(1)).Returns(userFavorites);

            // Act
            var result = userFavoriteService.GetUserFavorites(1);

            // Assert
            Assert.Equal(userFavorites, result);
        }
        [Fact]
        public void AddUserFavorite_WhenUserFavoriteAlreadyExists_ThrowsInvalidOperationException()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorites = new List<UserFavorite> { new UserFavorite { idUser = 1, idFood = 1 } };
            A.CallTo(() => repo.GetListById(1)).Returns(userFavorites);

            // Act
            Action result = () => userFavoriteService.AddUserFavorite(new UserFavorite { idUser = 1, idFood = 1 });

            // Assert
            Assert.Throws<InvalidOperationException>(result);
        }
        [Fact]
        public void AddUserFavorite_WhenUserFavoriteDoesNotExist_AddsUserFavorite()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorite = new UserFavorite { idUser = 1, idFood = 1 };
            A.CallTo(() => repo.GetByIdUserAndIdFood(1, 1)).Returns(null);

            // Act
            userFavoriteService.AddUserFavorite(userFavorite);

            // Assert
            A.CallTo(() => repo.Add(userFavorite)).MustHaveHappenedOnceExactly();
        }
        [Fact]
        public void UpdateUserFavorite_WhenUserFavoriteDoesNotExist_ThrowsUserFavoriteUpdateException()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorite = new UserFavorite { idUser = 1, idFood = 1 };
            A.CallTo(() => repo.GetByIdUserAndIdFood(1, 1)).Returns(null);

            // Act
            Action result = () => userFavoriteService.UpdateUserFavorite(userFavorite);

            // Assert
            Assert.Throws<UserFavoriteUpdateException>(result);
        }
        [Fact]
        public void UpdateUserFavorite_WhenUserFavoriteExists_UpdatesUserFavorite()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorite = new UserFavorite { idUser = 1, idFood = 1 };
            A.CallTo(() => repo.GetByIdUserAndIdFood(1, 1)).Returns(userFavorite);

            // Act
            userFavoriteService.UpdateUserFavorite(userFavorite);

            // Assert
            A.CallTo(() => repo.Update(userFavorite)).MustHaveHappenedOnceExactly();
        }
        [Fact]
        public void RemoveUserFavorite_WhenUserFavoriteDoesNotExist_ThrowsUserFavoriteDeleteException()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorite = new UserFavorite { idUser = 1, idFood = 1 };
            A.CallTo(() => repo.GetByIdUserAndIdFood(1, 1)).Returns(null);

            // Act
            Action result = () => userFavoriteService.RemoveUserFavorite(userFavorite);

            // Assert
            Assert.Throws<UserFavoriteDeleteException>(result);
        }
        [Fact]
        public void RemoveUserFavorite_WhenUserFavoriteExists_RemovesUserFavorite()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorite = new UserFavorite { idUser = 1, idFood = 1 };
            A.CallTo(() => repo.GetByIdUserAndIdFood(1, 1)).Returns(userFavorite);

            // Act
            userFavoriteService.RemoveUserFavorite(userFavorite);

            // Assert
            A.CallTo(() => repo.DeleteASingleFavorite(1, 1)).MustHaveHappenedOnceExactly();
        }
        [Fact]
        public void RemoveAllUserFavorites_WhenUserFavoriteDoesNotExist_ThrowsUserFavoriteDeleteException()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorite = new UserFavorite { idUser = 1, idFood = 1 };
            A.CallTo(() => repo.GetByIdUserAndIdFood(1, 1)).Returns(null);

            // Act
            Action result = () => userFavoriteService.RemoveAllUserFavorites(userFavorite);

            // Assert
            Assert.Throws<UserFavoriteDeleteException>(result);
        }
        [Fact]
        public void RemoveAllUserFavorites_WhenUserFavoriteExists_RemovesAllUserFavorites()
        {
            // Arrange
            var repo = A.Fake<IUserFavoriteRepository>();
            var userFavoriteService = new UserFavoritesService(repo);
            var userFavorite = new UserFavorite { idUser = 1, idFood = 1 };
            var userListFavorite = new List<UserFavorite>();
            userListFavorite.Add(userFavorite);
            A.CallTo(() => repo.GetListById(1)).Returns(userListFavorite);

            // Act
            userFavoriteService.RemoveAllUserFavorites(userFavorite);

            // Assert
            A.CallTo(() => repo.Delete(1)).MustHaveHappenedOnceExactly();
        }
    }
}
