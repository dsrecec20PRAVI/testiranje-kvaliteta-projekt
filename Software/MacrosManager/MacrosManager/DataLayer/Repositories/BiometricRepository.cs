using System;
using System.Collections.Generic;
using System.Linq;
using DataLayer.Exceptions;
using DataLayer.Indexes;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to biometrics in the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricRepository : IRepository<Biometric> {
        /// <summary>
        /// Adds a new biometric entity to the database.
        /// </summary>
        /// <param name="entity">The biometric entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(Biometric entity) {
            try {
                entity.id = IndexManager.GetNextId<Biometric>();
                using (var context = new MyAppModel()) {
                    context.Biometrics.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new BiometricInsertException("Failed to add biometric.", ex);
            }
        }

        /// <summary>
        /// Retrieves a biometric entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the biometric entity to retrieve.</param>
        /// <returns>The biometric entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public Biometric GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.Biometrics.Find(id);
                }
            } catch (Exception ex) {
                throw new BiometricException("Failed to retrieve biometric by ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves all biometric entities from the database.
        /// </summary>
        /// <returns>A collection of all biometric entities.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<Biometric> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.Biometrics.ToList();
                }
            } catch (Exception ex) {
                throw new BiometricException("Failed to retrieve all biometrics.", ex);
            }
        }

        /// <summary>
        /// Updates an existing biometric entity in the database.
        /// </summary>
        /// <param name="entity">The biometric entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(Biometric entity) {
            try {
                using (var context = new MyAppModel()) {
                    var existingEntity = context.Biometrics.Find(entity.id);

                    if (existingEntity != null) {
                        existingEntity.name = entity.name;
                        existingEntity.color = entity.color;
                        existingEntity.description = entity.description;
                        existingEntity.idMeasuringUnit = entity.idMeasuringUnit;

                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new BiometricUpdateException("Failed to update biometric.", ex);
            }
        }

        /// <summary>
        /// Deletes a biometric entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the biometric entity to delete.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var entityToDelete = context.Biometrics.Find(id);

                    if (entityToDelete != null) {
                        context.Biometrics.Remove(entityToDelete);
                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new BiometricDeleteException("Failed to delete biometric.", ex);
            }
        }
    }
}
