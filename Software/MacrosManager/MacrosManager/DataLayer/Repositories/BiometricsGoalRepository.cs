using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Exceptions;
using DataLayer.Indexes;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to biometrics goals in the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsGoalRepository : IBiometricsGoalRepository
    {
        /// <summary>
        /// Adds a new biometrics goal entity to the database.
        /// </summary>
        /// <param name="entity">The biometrics goal entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(BiometricsGoal entity) {
            try {
                entity.id = IndexManager.GetNextId<BiometricsGoal>();
                using (var context = new MyAppModel()) {
                    context.BiometricsGoals.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new BiometricsGoalInsertException("Failed to add biometrics goal.", ex);
            }
        }

        /// <summary>
        /// Retrieves a biometrics goal entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the biometrics goal entity to retrieve.</param>
        /// <returns>The biometrics goal entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public BiometricsGoal GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.BiometricsGoals.Find(id);
                }
            } catch (Exception ex) {
                throw new BiometricsGoalException("Failed to retrieve biometrics goal by ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves all biometrics goal entities from the database.
        /// </summary>
        /// <returns>A collection of all biometrics goal entities.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<BiometricsGoal> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.BiometricsGoals.ToList();
                }
            } catch (Exception ex) {
                throw new BiometricsGoalException("Failed to retrieve all biometrics goals.", ex);
            }
        }

        /// <summary>
        /// Updates an existing biometrics goal entity in the database.
        /// </summary>
        /// <param name="entity">The biometrics goal entity to be updated.</param>
        /// 
        public void Update(BiometricsGoal entity) {
            try {
                using (var context = new MyAppModel()) {
                    var existingEntity = context.BiometricsGoals.Find(entity.id);

                    if (existingEntity != null) {
                        existingEntity.idGoal = entity.idGoal;
                        existingEntity.idUser = entity.idUser;
                        existingEntity.idBiometrics = entity.idBiometrics;

                        existingEntity.isActive = entity.isActive;
                        existingEntity.endAmount = entity.endAmount;
                        existingEntity.completionDate = entity.completionDate;
                        existingEntity.startingnDate = entity.startingnDate;

                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new BiometricsGoalUpdateException("Failed to update biometrics goal.", ex);
            }
        }

        /// <summary>
        /// Deletes a biometrics goal entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the biometrics goal entity to delete.</param>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var entityToDelete = context.BiometricsGoals.Find(id);

                    if (entityToDelete != null) {
                        context.BiometricsGoals.Remove(entityToDelete);
                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new BiometricsGoalDeleteException("Failed to delete biometrics goal.", ex);
            }
        }

        /// <summary>
        /// Retrieves all biometrics goal entities associated with a specific user from the database.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of biometrics goal entities associated with the specified user.</returns>
        public List<BiometricsGoal> GetAllByUserId(int userId) {
            try {
                using (var context = new MyAppModel()) {
                    var query = from bg in context.BiometricsGoals
                                where bg.idUser == userId
                                select bg;
                    return query.ToList();
                }
            } catch (Exception ex) {
                throw new BiometricsGoalException("Failed to retrieve all user's biometrics goals.", ex);
            }
        }

        /// <summary>
        /// Retrieves all active biometrics goal entities associated with a specific user from the database.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of active biometrics goal entities associated with the specified user.</returns>
        public List<BiometricsGoal> getAllActiveByUserId(int userId) {
            try {
                using (var context = new MyAppModel()) {
                    var query = from bg in context.BiometricsGoals
                                where bg.completionDate >= DateTime.Today && bg.idUser == userId
                                select bg;
                    query = query.Include(bg => bg.Biometric);
                    query = query.Include(bg => bg.Biometric.MeasuringUnit);
                    query = query.Include(bg => bg.GoalExpectation);

                    return query.ToList();
                }
            } catch (Exception ex) {
                throw new BiometricsGoalException("Failed to retrieve all user's active biometrics goals.", ex);
            }
        }

        /// <summary>
        /// Retrieves all ended biometrics goal entities associated with a specific user from the database.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of ended biometrics goal entities associated with the specified user.</returns>
        public List<BiometricsGoal> getAllEndedByUserId(int userId) {
            try {
                using (var context = new MyAppModel()) {
                    var query = from bg in context.BiometricsGoals
                                where bg.completionDate < DateTime.Today && bg.idUser == userId
                                select bg;

                    query = query.Include(bg => bg.Biometric);
                    query = query.Include(bg => bg.Biometric.MeasuringUnit);
                    query = query.Include(bg => bg.GoalExpectation);

                    return query.ToList();
                }
            } catch (Exception ex) {
                throw new BiometricsGoalException("Failed to retrieve all user's ended biometrics goals.", ex);
            }
        }
    }
}
