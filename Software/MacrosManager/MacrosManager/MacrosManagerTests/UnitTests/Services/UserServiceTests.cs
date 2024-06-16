using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer.Services;
using DataLayer.Repositories;
using Xunit;
using DataLayer;
using BusinessLayer.Exceptions;
using FakeItEasy;
using DataLayer.Indexes;
using DataLayer.Exceptions;

namespace MacrosManagerTests.UnitTests.Services
{
    public class UserServiceTests
    {
        [Fact]
        public void UserService_WhenCalled_InitilizesRepository()
        {
            var userService = new UserService();

            Assert.NotNull(userService);
        }

        [Fact]
        public void GetAll_ReturnsAllUsers()
        {
            var repo = A.Fake<IUserRepository>();

            var users = new List<User>
            {
                new User { email="mail@mail.com" },
                new User { email="example@mail.com.hr" }
            };
            A.CallTo(() => repo.GetAll()).Returns(users);
            UserService userService = new UserService(repo);

            var result = userService.GetAll();

            Assert.Equal(users.Count, result.Count);
        }
        [Fact]
        public void GetUser_GivenEmailAndPassword_ReturnsUser()
        {
            var repo = A.Fake<IUserRepository>();
            var user = new User { email = "user@example.com" };
            user.password = SecurityService.HashPassword("password");
            A.CallTo(() => repo.GetUserByEmailAndPassword(user.email, user.password)).Returns(user);
            var userService = new UserService(repo);

            var result = userService.GetUser(user.email, "password");

            Assert.Equal(user, result);
        }

        [Fact]
        public void AddUser_GivenUser_SuccessfullyAddsUser()
        {
            var repo = A.Fake<IUserRepository>();
            var userService = new UserService(repo);
            var user = new User { email = "newuser@example.com", password = "newPassword" };

            userService.AddUser(user);

            A.CallTo(() => repo.Add(A<User>.That.Matches(u => u.email == user.email && u.password == user.password))).MustHaveHappenedOnceExactly();
        }

        [Fact]
        public void Exists_GivenUser_ReturnsBoolean()
        {
            var repo = A.Fake<IUserRepository>();
            var userService = new UserService(repo);
            var user = new User { email = "existinguser@example.com", password = "existingPassword" };

            A.CallTo(() => repo.Exists(user)).Returns(true);

            var exists = userService.Exists(user);

            Assert.True(exists);
        }

        [Fact]
        public void DeleteUser_GivenUserId_SuccessfullyDeletesUser()
        {
            var repo = A.Fake<IUserRepository>();
            var userService = new UserService(repo);
            int userId = 1;

            userService.DeleteUser(userId);

            A.CallTo(() => repo.Delete(userId)).MustHaveHappenedOnceExactly();
        }
        [Fact]
        public void GetAll_WhenRepoThrowsException_ThrowsUserException()
        {
            var repo = A.Fake<IUserRepository>();
            var ex = new UserInsertException("");
            A.CallTo(() => repo.GetAll()).Throws(ex);
            var userService = new UserService(repo);

            var exception = Assert.Throws<UserException>(() => userService.GetAll());

            Assert.Contains("Error occurred while retrieving users.", exception.Message);
        }
        [Fact]
        public void GetAll_WhenThrownException_ThrowsUserException()
        {
            var repo = A.Fake<IUserRepository>();
            var ex = new UserException("");
            A.CallTo(() => repo.GetAll()).Throws(ex);
            var userService = new UserService(repo);

            var exception = Assert.Throws<UserException>(() => userService.GetAll());

            Assert.Contains("Error occurred while retrieving users.", exception.Message);
        }

        [Fact]
        public void GetUser_WhenRepoThrowsException_ThrowsUserException()
        {
            var repo = A.Fake<IUserRepository>();
            var ex = new UserAuthenticationException("");
            A.CallTo(() => repo.GetUserByEmailAndPassword(A<string>.Ignored, A<string>.Ignored)).Throws(ex);
            var userService = new UserService(repo);

            var exception = Assert.Throws<UserException>(() => userService.GetUser("email@example.com", "password"));

            Assert.Contains("Error occurred while retrieving user.", exception.Message);
        }
        [Fact]
        public void GetUser_WhenThrownException_ThrowsUserException()
        {
            var repo = A.Fake<IUserRepository>();
            var ex = new UserException("");
            A.CallTo(() => repo.GetUserByEmailAndPassword(A<string>.Ignored, A<string>.Ignored)).Throws(ex);
            var userService = new UserService(repo);

            var exception = Assert.Throws<UserException>(() => userService.GetUser("email@example.com", "password"));

            Assert.Contains("Error occurred while retrieving user.", exception.Message);
        }

        [Fact]
        public void AddUser_WhenRepoThrowsException_ThrowsUserException()
        {
            var repo = A.Fake<IUserRepository>();
            var ex = new UserInsertException("");
            A.CallTo(() => repo.Add(A<User>.Ignored)).Throws(ex);
            var userService = new UserService(repo);
            var user = new User { email = "newuser@example.com", password = "newPassword" };

            var exception = Assert.Throws<UserException>(() => userService.AddUser(user));

            Assert.Contains("Error occurred while adding user.", exception.Message);
        }
        [Fact]
        public void AddUser_WhenThrownException_ThrowsUserException()
        {
            var repo = A.Fake<IUserRepository>();
            var ex = new UserException("");
            A.CallTo(() => repo.Add(A<User>.Ignored)).Throws(ex);
            var userService = new UserService(repo);
            var user = new User { email = "newuser@example.com", password = "newPassword" };

            var exception = Assert.Throws<UserException>(() => userService.AddUser(user));

            Assert.Contains("Error occurred while adding user.", exception.Message);
        }

        [Fact]
        public void Exists_WhenRepoThrowsException_ThrowsUserException()
        {
            var repo = A.Fake<IUserRepository>();
            var ex = new UserExistsException("");
            A.CallTo(() => repo.Exists(A<User>.Ignored)).Throws(ex);
            var userService = new UserService(repo);
            var user = new User { email = "existinguser@example.com", password = "existingPassword" };

            var exception = Assert.Throws<UserException>(() => userService.Exists(user));

            Assert.Contains("Error occurred while checking if the user exists.", exception.Message);
        }
        [Fact]
        public void Exists_WhenThrownException_ThrowsUserException()
        {
            var repo = A.Fake<IUserRepository>();
            var ex = new UserException("");
            A.CallTo(() => repo.Exists(A<User>.Ignored)).Throws(ex);
            var userService = new UserService(repo);
            var user = new User { email = "existinguser@example.com", password = "existingPassword" };

            var exception = Assert.Throws<UserException>(() => userService.Exists(user));

            Assert.Contains("Error occurred while checking if the user exists.", exception.Message);
        }

        [Fact]
        public void DeleteUser_WhenRepoThrowsException_ThrowsUserException()
        {
            var repo = A.Fake<IUserRepository>();
            var ex = new UserDeleteException("");
            A.CallTo(() => repo.Delete(A<int>.Ignored)).Throws(ex);
            var userService = new UserService(repo);

            var exception = Assert.Throws<UserException>(() => userService.DeleteUser(1));

            Assert.Contains("Error occurred while deleting user.", exception.Message);
        }
        [Fact]
        public void DeleteUser_WhenThrownException_ThrowsUserException()
        {
            var repo = A.Fake<IUserRepository>();
            var ex = new UserException("");
            A.CallTo(() => repo.Delete(A<int>.Ignored)).Throws(ex);
            var userService = new UserService(repo);

            var exception = Assert.Throws<UserException>(() => userService.DeleteUser(1));

            Assert.Contains("Error occurred while deleting user.", exception.Message);
        }
    }
}
