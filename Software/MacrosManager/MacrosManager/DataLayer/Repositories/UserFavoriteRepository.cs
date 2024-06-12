using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Exceptions;
using MacrosManagerTests.Interfaces;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to user favorites in the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class UserFavoriteRepository : IRepository<UserFavorite>, IUserFavoriteRepository {
        /// <summary>
        /// Adds a new user favorite to the database.
        /// </summary>
        /// <param name="entity">The user favorite to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(UserFavorite entity) {
            try {
                using (var context = new MyAppModel()) {
                    context.UserFavorites.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new UserFavoriteInsertException("Failed to add user favorite.", ex);
            }
        }

        /// <summary>
        /// Retrieves a user favorite by user ID from the database.
        /// </summary>
        /// <param name="idUser">The ID of the user for whom to retrieve the favorite.</param>
        /// <returns>The user favorite with the specified user ID.</returns>
        /// <author>dsrecec20</author>
        public UserFavorite GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.UserFavorites
                        .Where(x => x.idUser == id)
                        .AsEnumerable()
                        .ToList()
                        .FirstOrDefault();
                }
            } catch (Exception ex) {
                throw new UserFavoriteException("Failed to retrieve user favorite by ID.", ex);
            }
        }

        public List<UserFavorite> GetListById(int id)
        {
            try
            {
                using (var context = new MyAppModel())
                {
                    return context.UserFavorites.Where(uf => uf.idUser == id).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new UserFavoriteException("User doesn't have any favorites!", ex);
            }
        }

        /// <summary>
        /// Retrieves a user favorite by user ID and food ID from the database.
        /// </summary>
        /// <param name="idUser">The ID of the user.</param>
        /// <param name="idFood">The ID of the food.</param>
        /// <returns>The user favorite with the specified user ID and food ID.</returns>
        /// <author>dsrecec20</author>
        public UserFavorite GetByIdUserAndIdFood(int idUser, int idFood) {
            try {
                using (var context = new MyAppModel()) {
                    return context.UserFavorites
                        .Where(x => x.idUser == idUser && x.idFood == idFood)
                        .FirstOrDefault();
                }
            } catch (Exception ex) {
                throw new UserFavoriteException("Failed to retrieve user favorite by IdUser and IdFood.", ex);
            }
        }

        /// <summary>
        /// Retrieves all user favorites from the database.
        /// </summary>
        /// <returns>A collection of all user favorites.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<UserFavorite> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.UserFavorites.ToList();
                }
            } catch (Exception ex) {
                throw new UserFavoriteException("Failed to retrieve all user favorites.", ex);
            }
        }

        /// <summary>
        /// Updates an existing user favorite in the database.
        /// </summary>
        /// <param name="entity">The user favorite to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(UserFavorite entity) {
            try {
                using (var context = new MyAppModel()) {
                    var existingEntity = context.UserFavorites
                        .FirstOrDefault(x => x.idUser == entity.idUser && x.idFood == entity.idFood);

                    if (existingEntity != null) {
                        existingEntity.dateAdded = entity.dateAdded;

                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new UserFavoriteUpdateException("Failed to update user favorite.", ex);
            }
        }

        /// <summary>
        /// Deletes all user favorites of a user by user ID from the database.
        /// </summary>
        /// <param name="idUser">The ID of the user whose favorites should be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var favoritesToDelete = context.UserFavorites
                        .Where(x => x.idUser == id)
                        .ToList();

                    if (favoritesToDelete.Any()) {
                        context.UserFavorites.RemoveRange(favoritesToDelete);
                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new UserFavoriteDeleteException("Failed to delete user favorites.", ex);
            }
        }

        /// <summary>
        /// Deletes a specific user favorite by user ID and food ID from the database.
        /// </summary>
        /// <param name="idUser">The ID of the user.</param>
        /// <param name="idFood">The ID of the food.</param>
        /// <author>dsrecec20</author>
        public void DeleteASingleFavorite(int idUser, int idFood) {
            try {
                using (var context = new MyAppModel()) {
                    var favoriteToDelete = context.UserFavorites
                        .FirstOrDefault(x => x.idUser == idUser && x.idFood == idFood);

                    if (favoriteToDelete != null) {
                        context.UserFavorites.Remove(favoriteToDelete);
                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new UserFavoriteDeleteException("Failed to delete user favorite.", ex);
            }
        }
    }
}
