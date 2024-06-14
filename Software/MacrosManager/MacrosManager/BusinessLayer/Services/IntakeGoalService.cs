using System;
using System.Collections.Generic;
using BusinessLayer.Exceptions;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;

namespace BusinessLayer.Services {
    /// <summary>
    /// Service class for managing operations related to IntakeGoal entities.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeGoalService : IService<IntakeGoal> {
        private readonly IIntakeGoalRepository repository;
        /// <summary>
        /// Initializes a new instance of the IntakeGoalService class.
        /// </summary>
        /// <author>dsrecec20</author>
        public IntakeGoalService(IIntakeGoalRepository repository)
        {
            this.repository = repository;
        }

        public IntakeGoalService()
        {
            this.repository = new IntakeGoalRepository();
        }
        /// <summary>
        /// Retrieves all IntakeGoal entities.
        /// </summary>
        /// <returns>A list of IntakeGoal entities.</returns>
        /// <author>dsrecec20</author>
        public List<IntakeGoal> GetAll()
        {
            try
            {
                return (List<IntakeGoal>)repository.GetAll();
            }
            catch (IntakeGoalException ex)
            {
                throw new IntakeGoalServiceRetrieveException("Error retrieving intake goals.", ex);
            }
            catch (Exception ex)
            {
                throw new IntakeGoalServiceException("An unexpected error occurred in IntakeGoalService.", ex);
            }
        }
        /// <summary>
        /// Retrieves all IntakeGoal entities for a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of IntakeGoal entities for the specified user.</returns>
        /// <author>dsrecec20</author>
        public List<IntakeGoal> GetAllByUserId(int userId)
        {
            try
            {
                return (List<IntakeGoal>)repository.GetByUserId(userId);
            }
            catch (IntakeGoalException ex)
            {
                throw new IntakeGoalServiceRetrieveException("Error retrieving intake goals.", ex);
            }
            catch (Exception ex)
            {
                throw new IntakeGoalServiceException("An unexpected error occurred in IntakeGoalService.", ex);
            }
        }
        /// <summary>
        /// Adds a new IntakeGoal entity.
        /// </summary>
        /// <param name="newIntakeGoal">The IntakeGoal entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(IntakeGoal newIntakeGoal) {
            try {
                repository.Add(newIntakeGoal);
            } catch (IntakeGoalInsertException ex) {
                throw new IntakeGoalServiceInsertException("Error adding intake goal.", ex);
            } catch (Exception ex) {
                throw new IntakeGoalServiceException("An unexpected error occurred in IntakeGoalService.", ex);
            }
        }
        /// <summary>
        /// Updates an existing IntakeGoal entity.
        /// </summary>
        /// <param name="intakeGoalToUpdate">The IntakeGoal entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(IntakeGoal intakeGoalToUpdate) {
            try {
                repository.Update(intakeGoalToUpdate);
            } catch (IntakeGoalUpdateException ex) {
                throw new IntakeGoalServiceUpdateException("Error updating intake goal.", ex);
            } catch (Exception ex) {
                throw new IntakeGoalServiceException("An unexpected error occurred in IntakeGoalService.", ex);
            }
        }
        /// <summary>
        /// Deletes an IntakeGoal entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the IntakeGoal entity to be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                repository.Delete(id);
            } catch (IntakeGoalDeleteException ex) {
                throw new IntakeGoalServiceDeleteException("Error deleting intake goal.", ex);
            } catch (Exception ex) {
                throw new IntakeGoalServiceException("An unexpected error occurred in IntakeGoalService.", ex);
            }
        }
        /// <summary>
        /// Retrieves all active IntakeGoal entities for a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of active IntakeGoal entities for the specified user.</returns>
        public List<IntakeGoal> GetAllActiveByUserId(int userId)
        {
            try
            {
                return (List<IntakeGoal>)repository.GetAllActiveByUserId(userId);
            }
            catch (IntakeGoalException ex)
            {
                throw new IntakeGoalServiceRetrieveException("Error retrieving user's active intake goals.", ex);
            }
            catch (Exception ex)
            {
                throw new IntakeGoalServiceException("An unexpected error occurred in IntakeGoalService.", ex);
            }
        }
        /// <summary>
        /// Retrieves all ended IntakeGoal entities for a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of ended IntakeGoal entities for the specified user.</returns>
        public List<IntakeGoal> GetAllEndedByUserId(int userId)
        {
            try
            {
                return (List<IntakeGoal>)repository.GetAllEndedByUserId(userId);
            }
            catch (IntakeGoalException ex)
            {
                throw new IntakeGoalServiceRetrieveException("Error retrieving user's active intake goals.", ex);
            }
            catch (Exception ex)
            {
                throw new IntakeGoalServiceException("An unexpected error occurred in IntakeGoalService.", ex);
            }
        }
    }
}
