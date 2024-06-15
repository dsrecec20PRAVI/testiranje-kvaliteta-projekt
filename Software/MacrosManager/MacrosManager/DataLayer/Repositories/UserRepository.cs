using DataLayer.Exceptions;
using DataLayer.Indexes;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Threading.Tasks;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to users in the data layer.
    /// </summary>
    /// <authors>dsrecec20 & mcrnolatec</authors>
    public class UserRepository : IUserRepository {
        /// <summary>
        /// Retrieves all users from the database.
        /// </summary>
        /// <returns>A collection of all users.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<User> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.Users.ToList();
                }
            } catch (Exception ex) {
                throw new UserException("Failed to retrieve all users.", ex);
            }
        }

        /// <summary>
        /// Retrieves a user by email and password from the database.
        /// </summary>
        /// <param name="email">The email of the user.</param>
        /// <param name="password">The password of the user.</param>
        /// <returns>The user with the specified email and password.</returns>
        public User GetUserByEmailAndPassword(string email, string password) {
            try {
                using (var context = new MyAppModel()) {
                    var sql = from user in context.Users
                              where user.email == email && user.password == password
                              select user;

                    return sql.FirstOrDefault();
                }
            } catch (Exception ex) {
                throw new UserAuthenticationException("Failed to retrieve user by email and password.", ex);
            }
        }

        /// <summary>
        /// Retrieves a user by ID from the database.
        /// </summary>
        /// <param name="id">The ID of the user to retrieve.</param>
        /// <returns>The user with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public User GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.Users.Find(id);
                }
            } catch (Exception ex) {
                throw new UserException("Failed to retrieve user by ID.", ex);
            }
        }

        /// <summary>
        /// Adds a new user to the database.
        /// </summary>
        /// <param name="entity">The user to be added.</param>
        public void Add(User entity) {
            try {
                using (var context = new MyAppModel()) {
                    entity.id = IndexManager.GetNextId<User>();
                    context.Users.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new UserInsertException("Failed to add user.", ex);
            }
        }

        /// <summary>
        /// Deletes a user by ID from the database.
        /// </summary>
        /// <param name="id">The ID of the user to be deleted.</param>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var userToDelete = context.Users.Find(id);

                    if (userToDelete != null) {
                        context.Users.Remove(userToDelete);
                        context.SaveChanges();
                    } else
                    {
                        throw new UserException("User doesn't exist");
                    }
                }
            } catch (Exception ex) {
                throw new UserDeleteException("Failed to delete user.", ex);
            }
        }

        /// <summary>
        /// Updates an existing user in the database.
        /// </summary>
        /// <param name="entity">The user to be updated.</param>
        /// <author>dsrecec20</author>
        void IRepository<User>.Update(User entity) {
            try {
                if (entity == null) {
                    throw new ArgumentNullException(nameof(entity));
                }

                using (var context = new MyAppModel()) {
                    var existingUser = context.Users.Find(entity.id);

                    if (existingUser != null) {
                        existingUser.name = entity.name;
                        existingUser.email = entity.email;
                        existingUser.password = entity.password;
                        existingUser.sex = entity.sex;
                        existingUser.dateOfBirth = entity.dateOfBirth;
                        existingUser.lastname = entity.lastname;
                        existingUser.isAdmin = entity.isAdmin;

                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new UserUpdateException("Failed to update user.", ex);
            }
        }

        /// <summary>
        /// Asynchronously updates an existing user in the database.
        /// </summary>
        /// <param name="user">The user to be updated.</param>
        /// <returns>A boolean indicating whether the update was successful.</returns>
        /// <author>dsrecec20</author>
        public async Task<bool> UpdateUserAsync(User user) {
            try {
                if (user == null) {
                    return false;
                }

                using (var context = new MyAppModel()) {
                    var existingUser = await context.Users.FindAsync(user.id);

                    if (existingUser == null) {
                        return false;
                    }

                    context.Entry(existingUser).CurrentValues.SetValues(user);

                    await context.SaveChangesAsync();
                }

                return true;
            } catch (Exception ex) {
                throw new UserUpdateException("Failed to update user asynchronously.", ex);
            }
        }

        /// <summary>
        /// Checks if a user with the same email and password exists in the database.
        /// </summary>
        /// <param name="myUser">The user to check for existence.</param>
        /// <returns>A boolean indicating whether the user exists.</returns>
        public bool Exists(User myUser) {
            try {
                using (var context = new MyAppModel()) {
                    var sql = from user in context.Users
                              where user.email == myUser.email && user.password == myUser.password
                              select user;
                    return sql.Any();
                }
            } catch (Exception ex) {
                throw new UserExistsException("Failed to find the user.", ex);
            }
        }
    }
}
