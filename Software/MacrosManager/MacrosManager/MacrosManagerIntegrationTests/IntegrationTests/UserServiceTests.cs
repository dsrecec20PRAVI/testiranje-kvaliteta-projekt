using BusinessLayer.Services;
using DataLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using DataLayer;
using MacrosManagerIntegrationTests.DatabaseManagers;
using DataLayer.Exceptions;

namespace MacrosManagerIntegrationTests.IntegrationTests
{
    public class UserServiceTests
    {
        public UserServiceTests()
        {
            UserServiceDatabaseManager.Instance.Clear();
            UserServiceDatabaseManager.Instance.AddMockData();
        }
        private UserService InitializeUserService()
        {
            var userService = new UserService();
            return userService;
        }

        [Fact]
        public void AddUser_WhenUserIsValid_ShouldAddUser()
        {
            var userService = InitializeUserService();
            var user = new User { email = "testadd@example.com", password = "test", name = "Test", dateOfBirth= DateTime.Now, lastname="test", isAdmin=false, sex=false, username="test" };

            userService.AddUser(user);

            user.password = "test";
            var addedUser = userService.GetUser(user.email, user.password);
            Assert.NotNull(addedUser);
            Assert.Equal("testadd@example.com", addedUser.email);
        }

        [Fact]
        public void GetUser_WhenEmailAndPasswordMatch_ShouldReturnUser()
        {
            var userService = InitializeUserService();
            var user = new User { email = "example@email.com", password = "test", name="test"};

            var retrievedUser = userService.GetUser(user.email, user.password);

            Assert.NotNull(retrievedUser);
            Assert.Equal("test", retrievedUser.name);
        }

        [Fact]
        public void Exists_WhenUserExists_ShouldReturnTrue()
        {
            var userService = InitializeUserService();
            var user = new User { email = "example@email.com", password = "test", name = "test" };

            var exists = userService.Exists(user);

            Assert.True(exists);
        }

        [Fact]
        public void DeleteUser_WhenUserIdIsValid_ShouldRemoveUser()
        {
            var userService = InitializeUserService();
            var user = new User { email = "example@email.com", password = "test", name = "test" };

            userService.DeleteUser(27);

            var deletedUser = userService.GetUser(user.email, user.password);
            Assert.Null(deletedUser);
        }
        [Fact]
        public void DeleteUser_WhenUserIdIsNotValid_ShouldThrowException()
        {
            var userService = InitializeUserService();

            Assert.Throws<UserException>( () => userService.DeleteUser(100));
        }
        [Fact]
        public void Exists_WhenUserDoenstExists_ShouldReturnFalse()
        {
            var userService = InitializeUserService();
            var user = new User { email = "nonuser@email.com", password = "test", name = "test" };

            var exists = userService.Exists(user);

            Assert.False(exists);
        }
        [Fact]
        public void GetUser_WhenEmailAndPasswordDontMatch_ShouldReturnNull()
        {
            var userService = InitializeUserService();
            var user = new User { email = "nonuser@email.com", password = "test", name = "test" };

            var retrievedUser = userService.GetUser(user.email, user.password);

            Assert.Null(retrievedUser);
        }
        [Fact]
        public void AddUser_UserIsNotValid_ShouldThrowUserException()
        {
            var userService = InitializeUserService();
            var user = new User { };

            Assert.Throws<UserException>( () => userService.AddUser(user));

        }

    }
}
