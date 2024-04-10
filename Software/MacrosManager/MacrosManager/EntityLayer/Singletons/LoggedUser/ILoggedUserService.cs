using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLayer.Singletons.LoggedUser {
    /// <summary>
    /// Interface defining operations for managing the logged-in user state.
    /// </summary>
    /// Author: dsrecec20
    public interface ILoggedUserService {

        /// <summary>
        /// Gets the currently logged-in user.
        /// </summary>
        User User { get; }

        /// <summary>
        /// Gets a boolean indicating whether a user is currently logged in.
        /// </summary>
        bool IsLoggedIn { get; }

        /// <summary>
        /// Logs in the specified user.
        /// </summary>
        /// <param name="user">The user to log in.</param>
        void LogIn(User user);

        /// <summary>
        /// Logs out the currently logged-in user.
        /// </summary>
        void LogOut();

        /// <summary>
        /// Updates the information of the currently logged-in user.
        /// </summary>
        /// <param name="user">The user object with updated information.</param>
        /// <remarks>
        /// This method is used to refresh the information of the logged-in user without changing the login status.
        /// </remarks>
        void UpdateUser(User user);
    }
}
