using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Exceptions;
using DataLayer.Indexes;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to goal expectation entities in the data layer.
    /// </summary>
    public class GoalExpectationRepository : IRepository<GoalExpectation>, IGoalExpectationRepository
    {
        /// <summary>
        /// Adds a new goal expectation entity to the database.
        /// </summary>
        /// <param name="entity">The goal expectation entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(GoalExpectation entity) {
            try {
                entity.id = IndexManager.GetNextId<GoalExpectation>();
                using (var context = new MyAppModel()) {
                    context.GoalExpectations.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new GoalExpectationInsertException("Failed to add goal expectation.", ex);
            }
        }

        /// <summary>
        /// Retrieves a goal expectation entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the goal expectation entity to retrieve.</param>
        /// <returns>The goal expectation entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public GoalExpectation GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.GoalExpectations.Find(id);
                }
            } catch (Exception ex) {
                throw new GoalExpectationException("Failed to retrieve goal expectation by ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves all goal expectation entities from the database.
        /// </summary>
        /// <returns>A collection of all goal expectation entities.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<GoalExpectation> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.GoalExpectations.ToList();
                }
            } catch (Exception ex) {
                throw new GoalExpectationException("Failed to retrieve all goal expectations.", ex);
            }
        }

        /// <summary>
        /// Updates an existing goal expectation entity in the database.
        /// </summary>
        /// <param name="entity">The goal expectation entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(GoalExpectation entity) {
            try {
                using (var context = new MyAppModel()) {
                    var existingEntity = context.GoalExpectations.Find(entity.id);

                    if (existingEntity != null) {
                        // Update properties if needed
                        existingEntity.name = entity.name;
                        existingEntity.description = entity.description;

                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new GoalExpectationUpdateException("Failed to update goal expectation.", ex);
            }
        }

        /// <summary>
        /// Deletes a goal expectation entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the goal expectation entity to delete.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var entityToDelete = context.GoalExpectations.Find(id);

                    if (entityToDelete != null) {
                        context.GoalExpectations.Remove(entityToDelete);
                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new GoalExpectationDeleteException("Failed to delete goal expectation.", ex);
            }
        }
    }
}
