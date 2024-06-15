using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Exceptions;
using DataLayer.Indexes;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to measuring unit entities in the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class MeasuringUnitRepository : IMeasuringUnitRepository {
        /// <summary>
        /// Adds a new measuring unit entity to the database.
        /// </summary>
        /// <param name="entity">The measuring unit entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(MeasuringUnit entity) {
            try {
                using (var context = new MyAppModel()) {
                    entity.id = IndexManager.GetNextId<MeasuringUnit>();
                    context.MeasuringUnits.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new MeasuringUnitInsertException("Failed to add MeasuringUnit.", ex);
            }
        }

        /// <summary>
        /// Retrieves a measuring unit entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the measuring unit entity to retrieve.</param>
        /// <returns>The measuring unit entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public MeasuringUnit GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.MeasuringUnits.Find(id);
                }
            } catch (Exception ex) {
                throw new MeasuringUnitException("Failed to retrieve MeasuringUnit by ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves all measuring unit entities from the database.
        /// </summary>
        /// <returns>A collection of all measuring unit entities.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<MeasuringUnit> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.MeasuringUnits.ToList();
                }
            } catch (Exception ex) {
                throw new MeasuringUnitException("Failed to retrieve all MeasuringUnits.", ex);
            }
        }

        /// <summary>
        /// Updates an existing measuring unit entity in the database.
        /// </summary>
        /// <param name="entity">The measuring unit entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(MeasuringUnit entity) {
            try {
                if (entity == null) {
                    throw new ArgumentNullException(nameof(entity));
                }

                using (var context = new MyAppModel()) {
                    var existingEntity = context.MeasuringUnits.Find(entity.id);

                    if (existingEntity != null) {
                        existingEntity.name = entity.name;
                        existingEntity.abbreviation = entity.abbreviation;

                        context.SaveChanges();
                    } else
                    {
                        throw new MeasuringUnitUpdateException("Measuring unit doesn't exist.");
                    }
                }
            } catch (Exception ex) {
                throw new MeasuringUnitUpdateException("Failed to update MeasuringUnit.", ex);
            }
        }

        /// <summary>
        /// Deletes a measuring unit entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the measuring unit entity to delete.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var entityToDelete = context.MeasuringUnits.Find(id);

                    if (entityToDelete != null) {
                        context.MeasuringUnits.Remove(entityToDelete);
                        context.SaveChanges();
                    } else
                    {
                        throw new MeasuringUnitDeleteException("Failed to delete MeasuringUnit.");
                    }
                }
            } catch (Exception ex) {
                throw new MeasuringUnitDeleteException("Failed to delete MeasuringUnit.", ex);
            }
        }
    }
}
