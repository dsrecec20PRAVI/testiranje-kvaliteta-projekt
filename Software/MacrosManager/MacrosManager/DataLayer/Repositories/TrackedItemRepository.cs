using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Exceptions;
using DataLayer.Indexes;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to tracked items in the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class TrackedItemRepository : ITrackedItemRepository {
        /// <summary>
        /// Adds a new tracked item to the database.
        /// </summary>
        /// <param name="entity">The tracked item to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(TrackedItem entity) {
            try {
                entity.id = IndexManager.GetNextId<TrackedItem>();
                using (var context = new MyAppModel()) {
                    context.TrackedItems.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new TrackedItemInsertException("Failed to add TrackedItem.", ex);
            }
        }

        /// <summary>
        /// Retrieves a tracked item by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the tracked item to retrieve.</param>
        /// <returns>The tracked item with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public TrackedItem GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.TrackedItems.Find(id);
                }
            } catch (Exception ex) {
                throw new TrackedItemException("Failed to retrieve TrackedItem by ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves all tracked items from the database.
        /// </summary>
        /// <returns>A collection of all tracked items.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<TrackedItem> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.TrackedItems.ToList();
                }
            } catch (Exception ex) {
                throw new TrackedItemException("Failed to retrieve all TrackedItems.", ex);
            }
        }

        /// <summary>
        /// Updates an existing tracked item in the database.
        /// </summary>
        /// <param name="entity">The tracked item to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(TrackedItem entity) {
            try {
                if (entity == null) {
                    throw new ArgumentNullException(nameof(entity));
                }

                using (var context = new MyAppModel()) {
                    var existingEntity = context.TrackedItems.Find(entity.id);

                    if (existingEntity != null)
                    {
                        existingEntity.name = entity.name;
                        existingEntity.color = entity.color;
                        existingEntity.idMeasuringUnit = entity.idMeasuringUnit;

                        context.SaveChanges();
                    } else
                    {
                        throw new TrackedItemUpdateException("TrackedItem not found.");
                    }
                }
            } catch (Exception ex) {
                throw new TrackedItemUpdateException("Failed to update TrackedItem.", ex);
            }
        }

        /// <summary>
        /// Deletes a tracked item by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the tracked item to delete.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var entityToDelete = context.TrackedItems.Find(id);

                    if (entityToDelete != null) {
                        context.TrackedItems.Remove(entityToDelete);
                        context.SaveChanges();
                    } else
                    {
                        throw new TrackedItemDeleteException("TrackedItem not found.");
                    }
                }
            } catch (Exception ex) {
                throw new TrackedItemDeleteException("Failed to delete TrackedItem.", ex);
            }
        }
    }
}
