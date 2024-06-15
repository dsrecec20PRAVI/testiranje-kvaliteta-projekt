using BusinessLayer.Exceptions;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using DataLayer;
using System.Collections.Generic;
using System;

namespace BusinessLayer.Services {
    /// <summary>
    /// Service class for managing operations related to GoalExpectation entities.
    /// </summary>
    /// <author>dsrecec20</author>
    public class GoalExpectationService : IService<GoalExpectation> {
        private IGoalExpectationRepository repository;

        /// <summary>
        /// Initializes a new instance of the GoalExpectationService class.
        /// </summary>
        /// <author>dsrecec20</author>
        public GoalExpectationService() {
            repository = new GoalExpectationRepository();
        }

        public GoalExpectationService(IGoalExpectationRepository repository) {
            this.repository = repository;
        }

        public GoalExpectation GetGoalExpectation(int id) {
            try {
                return repository.GetById(id);
            } catch (GoalExpectationException ex) {
                throw new GoalExpectationServiceRetrieveException("Error retrieving goal expectation.", ex);
            } catch (Exception ex) {
                throw new GoalExpectationServiceException("An unexpected error occurred in GoalExpectationService.", ex);
            }
        }

        /// <summary>
        /// Retrieves all GoalExpectation entities.
        /// </summary>
        /// <returns>A list of GoalExpectation entities.</returns>
        /// <author>dsrecec20</author>
        public List<GoalExpectation> GetAll() {
            try {
                return (List<GoalExpectation>)repository.GetAll();
            } catch (GoalExpectationException ex) {
                throw new GoalExpectationServiceRetrieveException("Error retrieving goal expectations.", ex);
            } catch (Exception ex) {
                throw new GoalExpectationServiceException("An unexpected error occurred in GoalExpectationService.", ex);
            }
        }

        /// <summary>
        /// Adds a new GoalExpectation entity.
        /// </summary>
        /// <param name="newGoalExpectation">The GoalExpectation entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(GoalExpectation newGoalExpectation) {
            try {
                repository.Add(newGoalExpectation);
            } catch (GoalExpectationInsertException ex) {
                throw new GoalExpectationServiceInsertException("Error adding goal expectation.", ex);
            } catch (Exception ex) {
                throw new GoalExpectationServiceException("An unexpected error occurred in GoalExpectationService.", ex);
            }
        }

        /// <summary>
        /// Updates an existing GoalExpectation entity.
        /// </summary>
        /// <param name="goalExpectationToUpdate">The GoalExpectation entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(GoalExpectation goalExpectationToUpdate) {
            try {
                repository.Update(goalExpectationToUpdate);
            } catch (GoalExpectationUpdateException ex) {
                throw new GoalExpectationServiceUpdateException("Error updating goal expectation.", ex);
            } catch (Exception ex) {
                throw new GoalExpectationServiceException("An unexpected error occurred in GoalExpectationService.", ex);
            }
        }

        /// <summary>
        /// Deletes a GoalExpectation entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the GoalExpectation entity to be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                repository.Delete(id);
            } catch (GoalExpectationDeleteException ex) {
                throw new GoalExpectationServiceDeleteException("Error deleting goal expectation.", ex);
            } catch (Exception ex) {
                throw new GoalExpectationServiceException("An unexpected error occurred in GoalExpectationService.", ex);
            }
        }

        public object GetGoalExpectation(object idGoal, object idUser)
        {
            throw new NotImplementedException();
        }
    }
}
