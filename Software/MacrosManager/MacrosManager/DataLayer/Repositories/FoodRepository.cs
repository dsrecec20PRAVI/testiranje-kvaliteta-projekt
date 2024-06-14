using DataLayer.Exceptions;
using DataLayer.Indexes;
using DataLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer {
    /// <summary>
    /// Repository class for managing operations related to food entities in the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class FoodRepository : IRepository<Food>, IFoodRepository {
        /// <summary>
        /// Adds a new food entity to the database.
        /// </summary>
        /// <param name="entity">The food entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(Food entity) {
            try {
                entity.id = IndexManager.GetNextId<Food>();
                using (var context = new MyAppModel()) {
                    context.Foods.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new FoodInsertException("Failed to add food.", ex);
            }
        }

        /// <summary>
        /// Retrieves a food entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the food entity to retrieve.</param>
        /// <returns>The food entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public Food GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.Foods.Find(id);
                }
            } catch (Exception ex) {
                throw new FoodException("Failed to retrieve food by ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves all food entities from the database.
        /// </summary>
        /// <returns>A collection of all food entities.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<Food> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.Foods.ToList();
                }
            } catch (Exception ex) {
                throw new FoodException("Failed to retrieve all foods.", ex);
            }
        }

        /// <summary>
        /// Updates an existing food entity in the database.
        /// </summary>
        /// <param name="entity">The food entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(Food entity) {
            try {
                using (var context = new MyAppModel()) {
                    var existingEntity = context.Foods.Find(entity.id);

                    if (existingEntity != null) {
                        existingEntity.name = entity.name;
                        existingEntity.isLiquid = entity.isLiquid;
                        if (entity.isverified != null) {
                            existingEntity.isverified = entity.isverified;
                        }
                        existingEntity.description = entity.description;

                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new FoodUpdateException("Failed to update food.", ex);
            }
        }

        /// <summary>
        /// Deletes a food entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the food entity to delete.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var entityToDelete = context.Foods.Find(id);

                    if (entityToDelete != null) {
                        context.Foods.Remove(entityToDelete);
                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new FoodDeleteException("Failed to delete food.", ex);
            }
        }

        /// <summary>
        /// Retrieves a list of food entities based on a specified filter.
        /// </summary>
        /// <param name="filter">The filter string to match against food names.</param>
        /// <returns>A list of food entities that match the specified filter.</returns>
        public List<Food> GetFoodsByFilter(string filter) {
            try {
                using (var context = new MyAppModel()) {
                    return context.Foods.Where(f => f.name.Contains(filter)).ToList();
                }
            } catch (Exception ex) {
                throw new FoodException("Failed to retrieve foods by filter.", ex);
            }
        }

        /// <summary>
        /// Checks if a food with the specified name already exists in the database.
        /// </summary>
        /// <param name="name">The name of the food to check for existence.</param>
        /// <returns>True if the food with the specified name exists, otherwise false.</returns>
        public bool Exists(string name) {
            try {
                using (var context = new MyAppModel()) {
                    var sql = from food in context.Foods where food.name == name select food;
                    return sql.Any();
                }
            } catch (Exception ex) {
                throw new FoodException("Undefined error has occurred while entering food.", ex);
            }
        }
    }
}
