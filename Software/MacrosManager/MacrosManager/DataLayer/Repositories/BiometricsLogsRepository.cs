using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Exceptions;
using DataLayer.Indexes;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to biometrics logs in the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsLogsRepository : IRepository<BiometricsLog>, IBiometricsLogsRepository {
        /// <summary>
        /// Adds a new biometrics log entity to the database.
        /// </summary>
        /// <param name="entity">The biometrics log entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(BiometricsLog entity) {
            try {
                entity.id = IndexManager.GetNextId<BiometricsLog>();
                using (var context = new MyAppModel()) {
                    context.BiometricsLogs.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new BiometricsLogInsertException("Failed to add biometrics log.", ex);
            }
        }

        /// <summary>
        /// Retrieves a biometrics log entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the biometrics log entity to retrieve.</param>
        /// <returns>The biometrics log entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public BiometricsLog GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.BiometricsLogs.Find(id);
                }
            } catch (Exception ex) {
                throw new BiometricsLogException("Failed to retrieve biometrics log by ID.", ex);
            }
        }


        /// <summary>
        /// This method uses the given id and fetches all the metrics of that user with the SQL query 'where'
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="BiometricsLogException"></exception>
        public List<BiometricsLog> GetBiometricsLogByUserId(int id)
        {
            try
            {
                using (var context = new MyAppModel())
                {
                    return context.BiometricsLogs.Where(b => b.User.id == id).ToList();
                }
            } catch (Exception ex)
            {
                throw new BiometricsLogException("Failed to retrieve biometrics log by ID", ex);
            }
            
        }


        /// <summary>
        /// Retrieves all biometrics log entities from the database.
        /// </summary>
        /// <returns>A collection of all biometrics log entities.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<BiometricsLog> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.BiometricsLogs.ToList();
                }
            } catch (Exception ex) {
                throw new BiometricsLogException("Failed to retrieve all biometrics logs.", ex);
            }
        }

        /// <summary>
        /// Retrieves all biometrics log entities, including related Biometric and User entities, from the database.
        /// </summary>
        /// <returns>A list of biometrics log entities with related Biometric and User entities.</returns>
        /// <author>dsrecec20</author>
        public List<BiometricsLog> GetAllBiometricsLogs() {
            try {
                using (var context = new MyAppModel()) {
                    return context.BiometricsLogs
                        .Include("Biometric")
                        .Include("User")
                        .ToList();
                }
            } catch (Exception ex) {
                throw new BiometricsLogException("Failed to retrieve biometrics log.", ex);
            }
        }

        /// <summary>
        /// Updates an existing biometrics log entity in the database.
        /// </summary>
        /// <param name="entity">The biometrics log entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(BiometricsLog entity) {
            try {
                using (var context = new MyAppModel()) {
                    var existingEntity = context.BiometricsLogs.Find(entity.id);

                    if (existingEntity != null) {
                        existingEntity.date = entity.date;
                        existingEntity.value = entity.value;
                        existingEntity.idUser = entity.idUser;
                        existingEntity.idBiometrics = entity.idBiometrics;

                        context.SaveChanges();
                    } else {
                        throw new BiometricsLogUpdateException("Failed to update biometrics log.");
                    }
                }
            } catch (Exception ex) {
                throw new BiometricsLogUpdateException("Failed to update biometrics log.", ex);
            }
        }

        /// <summary>
        /// Method which specifically just updates the values of id == 1 and id == 2 (the id of weight is 1, and height 2)
        /// </summary>
        /// <author>Duje Blažević</author>
        public void UpdateHeightAndWeight(BiometricsLog entity)
        {
            try
            {
                using (var context = new MyAppModel())
                {
                    var existingEntity = context.BiometricsLogs.Find(entity.id);

                    if (existingEntity != null)
                    {
                        if (existingEntity.idBiometrics == 1)
                        {
                            existingEntity.value = entity.value;
                        }
                        if (existingEntity.idBiometrics == 2)
                        {
                            existingEntity.value = entity.value;
                        }
                        context.SaveChanges();
                    }
                }
            }catch(Exception ex)
            {
                throw new BiometricsLogUpdateException("Failed to update biometrics log.", ex);
            }
        }

        /// <summary>
        /// Deletes a biometrics log entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the biometrics log entity to delete.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var entityToDelete = context.BiometricsLogs.Find(id);

                    if (entityToDelete != null) {
                        context.BiometricsLogs.Remove(entityToDelete);
                        context.SaveChanges();
                    } else {
                        throw new BiometricsLogDeleteException("Failed to delete biometrics log.");
                    }
                }
            } catch (Exception ex) {
                throw new BiometricsLogDeleteException("Failed to delete biometrics log.", ex);
            }
        }

        /// <summary>
        /// Retrieves all biometrics log entities associated with a specific Biometric and User from the database.
        /// </summary>
        /// <param name="biometric">The Biometric entity.</param>
        /// <param name="user">The User entity.</param>
        /// <returns>A list of biometrics log entities associated with the specified Biometric and User.</returns>
        public List<BiometricsLog> GetByBiometric(Biometric biometric, User user) {
            try {
                using (var context = new MyAppModel()) {
                    var query = from bl in context.BiometricsLogs
                                where bl.idUser == user.id && bl.idBiometrics == biometric.id
                                select bl;
                    query = query.Include(bl => bl.Biometric);

                    return query.ToList();
                }
            } catch (Exception ex) {
                throw new BiometricsLogException("Failed to retrieve all biometrics logs.", ex);
            }
        }
    }
}
