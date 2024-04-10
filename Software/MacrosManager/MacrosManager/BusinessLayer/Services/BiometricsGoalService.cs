using DataLayer.Repositories;
using System;
using System.Collections.Generic;
using BusinessLayer.Exceptions;
using DataLayer.Exceptions;
using DataLayer;
using System.Collections.ObjectModel;

namespace BusinessLayer.Services {
    /// <summary>
    /// Service class for managing operations related to BiometricsGoal entities.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsGoalService : IService<BiometricsGoal> {
        private BiometricsGoalRepository repository;

        /// <summary>
        /// Initializes a new instance of the BiometricsGoalService class.
        /// </summary>
        /// <author>dsrecec20</author>
        public BiometricsGoalService() {
            repository = new BiometricsGoalRepository();
        }

        /// <summary>
        /// Retrieves all BiometricsGoal entities.
        /// </summary>
        /// <returns>A list of BiometricsGoal entities.</returns>
        /// <author>dsrecec20</author>
        public List<BiometricsGoal> GetAll() {
            try {
                return (List<BiometricsGoal>)repository.GetAll();
            } catch (BiometricsGoalException ex) {
                throw new BiometricsGoalServiceRetrieveException("Error retrieving biometrics goals.", ex);
            } catch (Exception ex) {
                throw new BiometricsGoalServiceException("An unexpected error occurred in BiometricsGoalService.", ex);
            }
        }

        /// <summary>
        /// Retrieves all BiometricsGoal entities, including additional details.
        /// </summary>
        /// <returns>A list of BiometricsGoal entities with extended information.</returns>
        /// <author>dsrecec20</author>
        public List<BiometricsGoal> GetAllBiometricsGoals() {
            try {
                return (List<BiometricsGoal>)repository.GetAll();
            } catch (BiometricsGoalException ex) {
                throw new BiometricsGoalServiceRetrieveException("Error retrieving biometrics goals.", ex);
            } catch (Exception ex) {
                throw new BiometricsGoalServiceException("An unexpected error occurred in BiometricsGoalService.", ex);
            }
        }

        /// <summary>
        /// Retrieves a specific BiometricsGoal entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the BiometricsGoal entity to retrieve.</param>
        /// <returns>The BiometricsGoal entity.</returns>
        /// <author>dsrecec20</author>
        public BiometricsGoal Get(int id) {
            try {
                return repository.GetById(id);
            } catch (BiometricsGoalException ex) {
                throw new BiometricsGoalServiceRetrieveException("Error retrieving biometrics goals.", ex);
            } catch (Exception ex) {
                throw new BiometricsGoalServiceException("An unexpected error occurred in BiometricsGoalService.", ex);
            }
        }

        /// <summary>
        /// Adds a new BiometricsGoal entity.
        /// </summary>
        /// <param name="newBiometricsGoal">The BiometricsGoal entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(BiometricsGoal newBiometricsGoal) {
            try {
                repository.Add(newBiometricsGoal);
            } catch (BiometricsGoalInsertException ex) {
                throw new BiometricsGoalServiceInsertException("Error adding biometrics goal.", ex);
            } catch (Exception ex) {
                throw new BiometricsGoalServiceException("An unexpected error occurred in BiometricsGoalService.", ex);
            }
        }

        /// <summary>
        /// Updates an existing BiometricsGoal entity.
        /// </summary>
        /// <param name="biometricsGoalToUpdate">The BiometricsGoal entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(BiometricsGoal biometricsGoalToUpdate) {
            try {
                repository.Update(biometricsGoalToUpdate);
            } catch (BiometricsGoalUpdateException ex) {
                throw new BiometricsGoalServiceUpdateException("Error updating biometrics goal.", ex);
            } catch (Exception ex) {
                throw new BiometricsGoalServiceException("An unexpected error occurred in BiometricsGoalService.", ex);
            }
        }

        /// <summary>
        /// Deletes a BiometricsGoal entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the BiometricsGoal entity to be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                repository.Delete(id);
            } catch (BiometricsGoalDeleteException ex) {
                throw new BiometricsGoalServiceDeleteException("Error deleting biometrics goal.", ex);
            } catch (Exception ex) {
                throw new BiometricsGoalServiceException("An unexpected error occurred in BiometricsGoalService.", ex);
            }
        }

        /// <summary>
        /// Retrieves all BiometricsGoal entities associated with a specific user ID.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of BiometricsGoal entities for the specified user.</returns>
        /// <author>dsrecec20</author>
        public List<BiometricsGoal> GetAllByUserId(int userId) {
            try {
                return (List<BiometricsGoal>)repository.GetAllByUserId(userId);
            } catch (BiometricsGoalException ex) {
                throw new BiometricsGoalServiceRetrieveException("Error retrieving user's biometrics goals.", ex);
            } catch (Exception ex) {
                throw new BiometricsGoalServiceException("An unexpected error occurred in BiometricsGoalService.", ex);
            }
        }

        /// <summary>
        /// Retrieves all active BiometricsGoal entities associated with a specific user ID.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of active BiometricsGoal entities for the specified user.</returns>
        public List<BiometricsGoal> GetAllActiveByUserId(int userId) {
            try {
                return (List<BiometricsGoal>)repository.getAllActiveByUserId(userId);
            } catch (BiometricsGoalException ex) {
                throw new BiometricsGoalServiceRetrieveException("Error retrieving user's active biometrics goals.", ex);
            } catch (Exception ex) {
                throw new BiometricsGoalServiceException("An unexpected error occurred in BiometricsGoalService.", ex);
            }
        }

        /// <summary>
        /// Retrieves all ended BiometricsGoal entities associated with a specific user ID.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of ended BiometricsGoal entities for the specified user.</returns>
        public List<BiometricsGoal> GetAllEndedByUserId(int userId) {
            try {
                return (List<BiometricsGoal>)repository.getAllEndedByUserId(userId);
            } catch (BiometricsGoalException ex) {
                throw new BiometricsGoalServiceRetrieveException("Error retrieving user's ended biometrics goals.", ex);
            } catch (Exception ex) {
                throw new BiometricsGoalServiceException("An unexpected error occurred in BiometricsGoalService.", ex);
            }
        }
    }
}
