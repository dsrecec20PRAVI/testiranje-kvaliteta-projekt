using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Exceptions;
using DataLayer.Indexes;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to intake type entities in the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeTypeRepository : IRepository<IntakeType>, IIntakeTypeRepository {
        /// <summary>
        /// Adds a new intake type entity to the database.
        /// </summary>
        /// <param name="entity">The intake type entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(IntakeType entity) {
            try {
                entity.id = IndexManager.GetNextId<IntakeType>();
                using (var context = new MyAppModel()) {
                    context.IntakeTypes.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new IntakeTypeInsertException("Failed to add IntakeType.", ex);
            }
        }

        /// <summary>
        /// Retrieves an intake type entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the intake type entity to retrieve.</param>
        /// <returns>The intake type entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public IntakeType GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.IntakeTypes.Find(id);
                }
            } catch (Exception ex) {
                throw new IntakeTypeException("Failed to retrieve IntakeType by ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves all intake type entities from the database.
        /// </summary>
        /// <returns>A collection of all intake type entities.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<IntakeType> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.IntakeTypes.ToList();
                }
            } catch (Exception ex) {
                throw new IntakeTypeException("Failed to retrieve all IntakeTypes.", ex);
            }
        }

        /// <summary>
        /// Updates an existing intake type entity in the database.
        /// </summary>
        /// <param name="entity">The intake type entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(IntakeType entity) {
            try {
                if (entity == null) {
                    throw new ArgumentNullException(nameof(entity));
                }

                using (var context = new MyAppModel()) {
                    var existingEntity = context.IntakeTypes.Find(entity.id);

                    if (existingEntity != null) {
                        existingEntity.type = entity.type;

                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new IntakeTypeUpdateException("Failed to update IntakeType.", ex);
            }
        }

        /// <summary>
        /// Deletes an intake type entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the intake type entity to delete.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var entityToDelete = context.IntakeTypes.Find(id);

                    if (entityToDelete != null) {
                        context.IntakeTypes.Remove(entityToDelete);
                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new IntakeTypeDeleteException("Failed to delete IntakeType.", ex);
            }
        }
    }
}
