using BusinessLayer.Exceptions;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Indexes;
using DataLayer.Repositories;
using System;
using System.Collections.Generic;

namespace BusinessLayer.Services {
    /// <summary>
    /// Provides services for managing user-related operations.
    /// </summary>
    /// <author>mcrnolatec</author>
    public class UserService {
        private IUserRepository repository;

        /// <summary>
        /// Initializes a new instance of the UserService class.
        /// </summary>
        public UserService() {
            this.repository = new UserRepository();
        }

        public UserService(IUserRepository repository)
        {
            this.repository = repository;
        }

        /// <summary>
        /// Gets all users.
        /// </summary>
        /// <returns>A list of all users.</returns>
        /// <author>vdraganic21</author>
        public List<User> GetAll()
        {
            try
            {
                return (List<User>)repository.GetAll();
            }
            catch (UserException ex)
            {
                throw new UserException("Error occurred while retrieving users.", ex);
            }
            catch (Exception ex)
            {
                throw new UserException("An unexpected error occurred in UserService.", ex);
            }
        }

        /// <summary>
        /// Gets a user by email and password.
        /// </summary>
        /// <param name="email">The email of the user.</param>
        /// <param name="password">The hashed password of the user.</param>
        /// <returns>The user with the specified email and password.</returns>
        public User GetUser(string email, string password) {
            try
            {
                password = SecurityService.HashPassword(password);
                return repository.GetUserByEmailAndPassword(email, password);
            } catch (UserException ex)
            {
                throw new UserException("Error occurred while retrieving user.", ex);
            } catch (Exception ex)
            {
                throw new UserException("An unexpected error occurred in UserService.", ex);
            }            
        }

        /// <summary>
        /// Adds a new user.
        /// </summary>
        /// <param name="user">The user to be added.</param>
        public void AddUser(User user) {
            try
            {
                user.password = SecurityService.HashPassword(user.password);
                repository.Add(user);
            } catch (UserException ex)
            {
                throw new UserException("Error occurred while adding user.", ex);
            } catch (Exception ex)
            {
                throw new UserException("An unexpected error occurred in UserService.", ex);
            }
        }

        /// <summary>
        /// Checks if a user already exists.
        /// </summary>
        /// <param name="user">The user to check.</param>
        /// <returns>True if the user already exists; otherwise, false.</returns>
        public bool Exists(User user) {
            try
            {
                user.password = SecurityService.HashPassword(user.password);
                if (!repository.Exists(user))
                {
                    return false;
                }
                return true;
            } catch (UserException ex)
            {
                throw new UserException("Error occurred while checking if the user exists.", ex);
            } catch (Exception ex)
            {
                throw new UserException("An unexpected error occurred in UserService.", ex);
            }            
        }

        /// <summary>
        /// Deletes a user.
        /// </summary>
        /// <param name="id">The ID of the user to delete.</param>
        /// <author>vdraganic21</author>
        public void DeleteUser(int id)
        {
            try
            {
                repository.Delete(id);
            }
            catch (UserException ex)
            {
                throw new UserException("Error occurred while deleting user.", ex);
            }
            catch (Exception ex)
            {
                throw new UserException("An unexpected error occurred while deleting the user.", ex);
            }
        }
    }
}
