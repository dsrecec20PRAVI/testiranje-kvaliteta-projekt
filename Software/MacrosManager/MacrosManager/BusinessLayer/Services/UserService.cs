using DataLayer;
using DataLayer.Indexes;
using DataLayer.Repositories;
using System;

namespace BusinessLayer.Services {
    /// <summary>
    /// Provides services for managing user-related operations.
    /// </summary>
    /// <author>mcrnolatec</author>
    public class UserService {
        private UserRepository repository;

        /// <summary>
        /// Initializes a new instance of the UserService class.
        /// </summary>
        public UserService() {
            repository = new UserRepository();
        }

        /// <summary>
        /// Gets a user by email and password.
        /// </summary>
        /// <param name="email">The email of the user.</param>
        /// <param name="password">The hashed password of the user.</param>
        /// <returns>The user with the specified email and password.</returns>
        public User GetUser(string email, string password) {
            password = SecurityService.HashPassword(password);
            return repository.GetUserByEmailAndPassword(email, password);
        }

        /// <summary>
        /// Adds a new user.
        /// </summary>
        /// <param name="user">The user to be added.</param>
        public void AddUser(User user) {
            user.id = IndexManager.GetNextId<User>();
            repository.Add(user);
        }

        /// <summary>
        /// Checks if a user already exists.
        /// </summary>
        /// <param name="user">The user to check.</param>
        /// <returns>True if the user already exists; otherwise, false.</returns>
        public bool Exists(User user) {
            user.password = SecurityService.HashPassword(user.password);
            if (!repository.Exists(user)) {
                return false;
            }
            return true;
        }
    }
}
