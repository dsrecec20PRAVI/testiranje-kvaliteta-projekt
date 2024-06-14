using EntityLayer.Singletons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using DataLayer;

namespace MacrosManagerTests.UnitTests
{
    public class LoggedUserSingletonTests
    {
        [Fact]
        public void Singleton_Instance_IsNotNull()
        {
            var instance = LoggedUserSingleton.Instance;

            Assert.NotNull(instance);
        }

        [Fact]
        public void LogIn_SetsUserAndIsLoggedIn()
        {
            var user = new User();
            var instance = LoggedUserSingleton.Instance;

            instance.LogIn(user);

            Assert.Equal(user, instance.User);
            Assert.True(instance.IsLoggedIn);

            instance.LogOut();
        }

        [Fact]
        public void LogOut_ResetsUserAndIsLoggedIn()
        {
            var user = new User();
            var instance = LoggedUserSingleton.Instance;
            instance.LogIn(user);

            instance.LogOut();

            Assert.Null(instance.User);
            Assert.False(instance.IsLoggedIn);
        }

        [Fact]
        public void UpdateUser_UpdatesUserInfo()
        {
            var user = new User();
            var updatedUser = new User();
            var instance = LoggedUserSingleton.Instance;

            instance.LogIn(user);
            instance.UpdateUser(updatedUser);

            Assert.Equal(updatedUser, instance.User);
            Assert.True(instance.IsLoggedIn);

            instance.LogOut();
        }

        [Fact]
        public void Singleton_MaintainsSingleInstance()
        {
            var instance1 = LoggedUserSingleton.Instance;
            var instance2 = LoggedUserSingleton.Instance;

            Assert.Same(instance1, instance2);
        }
    }
}
