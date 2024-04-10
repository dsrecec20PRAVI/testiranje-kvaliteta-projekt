using DataLayer;
using EntityLayer.Singletons.LoggedUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLayer.Singletons
{
    /// <summary>
    /// Singleton class implementing the ILoggedUserService interface for managing the state of the logged-in user.
    /// </summary>
    /// Authors: mcrnolatec & dsrecec20
    public sealed class LoggedUserSingleton : ILoggedUserService {
        private static LoggedUserSingleton instance;
        private static readonly object lockObject = new object();

        /// <summary>
        /// Gets the currently logged-in user.
        /// </summary>
        public User User { get; private set; }

        /// <summary>
        /// Gets a boolean indicating whether a user is currently logged in.
        /// </summary>
        public bool IsLoggedIn { get; private set; }

        private LoggedUserSingleton()
        {            
            User = null;
            IsLoggedIn = false;
        }

        /// <summary>
        /// Gets the singleton instance of LoggedUserSingleton.
        /// </summary>
        public static LoggedUserSingleton Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new LoggedUserSingleton();
                        }
                    }
                }
                return instance;
            }
        }

        /// <summary>
        /// Logs in the specified user.
        /// </summary>
        /// <param name="user">The user to log in.</param>
        public void LogIn(User user)
        {
            User = user;
            IsLoggedIn = true;
        }

        /// <summary>
        /// Logs out the currently logged-in user.
        /// </summary>
        public void LogOut()
        {
            User = null;
            IsLoggedIn = false;
        }

        /// <summary>
        /// Updates the information of the currently logged-in user.
        /// </summary>
        /// <param name="user">The user object with updated information.</param>
        /// <remarks>
        /// This method is used to refresh the information of the logged-in user without changing the login status.
        /// </remarks>
        public void UpdateUser(User user)
        {
            User = user;
        }
    }
}
