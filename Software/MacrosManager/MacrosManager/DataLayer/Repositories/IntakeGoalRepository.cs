using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Exceptions;
using DataLayer.Indexes;
using EntityLayer.Singletons;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to intake goal entities in the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeGoalRepository : IRepository<IntakeGoal> {
        /// <summary>
        /// Adds a new intake goal entity to the database.
        /// </summary>
        /// <param name="entity">The intake goal entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(IntakeGoal entity) {
            try {
                bool isLoggedIn = LoggedUserSingleton.Instance.IsLoggedIn;
                entity.id = IndexManager.GetNextId<IntakeGoal>();

                using (var context = new MyAppModel()) {
                    context.IntakeGoals.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new IntakeGoalInsertException("Failed to add IntakeGoal.", ex);
            }
        }

        /// <summary>
        /// Retrieves an intake goal entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the intake goal entity to retrieve.</param>
        /// <returns>The intake goal entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public IntakeGoal GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.IntakeGoals.Find(id);
                }
            } catch (Exception ex) {
                throw new IntakeGoalException("Failed to retrieve IntakeGoal by ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves a list of intake goal entities based on a user's ID from the database.
        /// </summary>
        /// <param name="userId">The ID of the user to retrieve intake goals for.</param>
        /// <returns>A list of intake goal entities associated with the specified user.</returns>
        /// <author>dsrecec20</author>
        public List<IntakeGoal> GetByUserId(int userId) {
            try {
                using (var context = new MyAppModel()) {
                    var query = from ig in context.IntakeGoals
                                where ig.idUser == userId
                                select ig;

                    return query.ToList();
                }
            } catch (Exception ex) {
                throw new IntakeGoalException("Failed to retrieve IntakeGoals by user ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves all intake goal entities from the database.
        /// </summary>
        /// <returns>A collection of all intake goal entities.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<IntakeGoal> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.IntakeGoals.ToList();
                }
            } catch (Exception ex) {
                throw new IntakeGoalException("Failed to retrieve all IntakeGoals.", ex);
            }
        }

        /// <summary>
        /// Updates an existing intake goal entity in the database.
        /// </summary>
        /// <param name="entity">The intake goal entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(IntakeGoal entity) {
            try {
                if (entity == null) {
                    throw new ArgumentNullException(nameof(entity));
                }

                using (var context = new MyAppModel()) {
                    var existingEntity = context.IntakeGoals.Find(entity.id);

                    if (existingEntity != null) {
                        existingEntity.idTrackedItem = entity.idTrackedItem;
                        existingEntity.idUser = entity.idUser;
                        existingEntity.amount = entity.amount;
                        existingEntity.intakeDate = entity.intakeDate;
                        existingEntity.endDate = entity.endDate;
                        existingEntity.idGoalExpectation = entity.idGoalExpectation;

                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new IntakeGoalUpdateException("Failed to update IntakeGoal.", ex);
            }
        }

        /// <summary>
        /// Deletes an intake goal entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the intake goal entity to delete.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var entityToDelete = context.IntakeGoals.Find(id);

                    if (entityToDelete != null) {
                        context.IntakeGoals.Remove(entityToDelete);
                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new IntakeGoalDeleteException("Failed to delete IntakeGoal.", ex);
            }
        }

        /// <summary>
        /// Retrieves a list of all user's active intake goal entities from the database.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of active intake goal entities associated with the specified user.</returns>
        public List<IntakeGoal> GetAllActiveByUserId(int userId) {
            try {
                using (var context = new MyAppModel()) {
                    var query = from ig in context.IntakeGoals
                                where ig.endDate >= DateTime.Today && ig.idUser == userId
                                select ig;

                    query = query.Include(ig => ig.TrackedItem);
                    query = query.Include(ig => ig.TrackedItem.MeasuringUnit);
                    query = query.Include(ig => ig.GoalExpectation);

                    return query.ToList();
                }
            } catch (Exception ex) {
                throw new BiometricsGoalException("Failed to retrieve all user's active intake goals.", ex);
            }
        }

        /// <summary>
        /// Retrieves a list of all user's ended intake goal entities from the database.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of ended intake goal entities associated with the specified user.</returns>
        public List<IntakeGoal> GetAllEndedByUserId(int userId) {
            try {
                using (var context = new MyAppModel()) {
                    var query = from ig in context.IntakeGoals
                                where ig.endDate < DateTime.Today && ig.idUser == userId
                                select ig;

                    query = query.Include(ig => ig.TrackedItem);
                    query = query.Include(ig => ig.TrackedItem.MeasuringUnit);
                    query = query.Include(ig => ig.GoalExpectation);

                    return query.ToList();
                }
            } catch (Exception ex) {
                throw new BiometricsGoalException("Failed to retrieve all user's ended intake goals.", ex);
            }
        }
    }
}
