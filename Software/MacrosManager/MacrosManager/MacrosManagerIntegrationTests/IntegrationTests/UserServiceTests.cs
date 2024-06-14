using BusinessLayer.Services;
using DataLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using DataLayer;

namespace MacrosManagerIntegrationTests.IntegrationTests
{
    public class UserServiceTests
    {/*
        private UserService InitializeUserService()
        {
            var userService = new UserService();
            return userService;
        }

        [Fact]
        public void AddUser_ShouldAddUser_WhenUserIsValid()
        {
            var userService = InitializeUserService();
            var user = new User { email = "testadd@example.com", password = "hashedpassword", name = "TestUser" };

            userService.AddUser(user);

            var addedUser = userService.GetUser(user.email, user.password);
            Assert.NotNull(addedUser);
            Assert.Equal("testadd@example.com", addedUser.email);
        }

        [Fact]
        public void GetUser_ShouldReturnUser_WhenEmailAndPasswordMatch()
        {
            // Arrange
            var userService = InitializeUserService();
            var user = new User { email = "testget@example.com", password = "hashedpassword", name = "Test Get User" };
            userService.AddUser(user);

            // Act
            var retrievedUser = userService.GetUser("testget@example.com", "hashedpassword");

            // Assert
            Assert.NotNull(retrievedUser);
            Assert.Equal("Test Get User", retrievedUser.name);
        }

        [Fact]
        public void Exists_ShouldReturnTrue_WhenUserExists()
        {
            // Arrange
            var userService = InitializeUserService();
            var user = new User { email = "testexists@example.com", password = "hashedpassword", name = "Test Exists User" };
            userService.AddUser(user);

            // Act
            var exists = userService.Exists(user);

            // Assert
            Assert.True(exists);
        }

        [Fact]
        public void DeleteUser_ShouldRemoveUser_WhenUserIdIsValid()
        {
            // Arrange
            var userService = InitializeUserService();
            var user = new User { email = "testdelete@example.com", password = "hashedpassword", name = "Test Delete User" };
            userService.AddUser(user);

            // Retrieve the user to get the ID (assuming IDs are auto-generated)
            var addedUser = userService.GetUser(user.email, user.password);

            // Act
            userService.DeleteUser(addedUser.id);

            // Assert
            var deletedUser = userService.GetUser(user.email, user.password);
            Assert.Null(deletedUser);
        }*/
    }
}
