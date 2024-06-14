using DataLayer.Repositories;
using System;
using System.Collections.Generic;
using BusinessLayer.Exceptions;
using DataLayer.Exceptions;
using DataLayer;

namespace BusinessLayer.Services {
    /// <summary>
    /// Service class for managing operations related to Biometric entities.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricService : IService<Biometric> {
        private readonly IRepository<Biometric> repository;

        /// <summary>
        /// Initializes a new instance of the BiometricService class.
        /// </summary>
        /// <author>dsrecec20</author>
        public BiometricService(IRepository<Biometric> repository) {
            this.repository = repository;
        }

        public BiometricService()
        {
            this.repository = new BiometricRepository();
        }

        /// <summary>
        /// Retrieves all Biometric entities.
        /// </summary>
        /// <returns>A list of Biometric entities.</returns>
        /// <author>dsrecec20</author>
        public List<Biometric> GetAll() {
            try {
                return (List<Biometric>)repository.GetAll();
            } catch (BiometricException ex) {
                throw new BiometricServiceRetrieveException("Error retrieving biometrics.", ex);
            } catch (Exception ex) {
                throw new BiometricServiceException("An unexpected error occurred in BiometricService.", ex);
            }
        }

        /// <summary>
        /// Adds a new Biometric entity.
        /// </summary>
        /// <param name="newBiometric">The Biometric entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(Biometric newBiometric) {
            try {
                repository.Add(newBiometric);
            } catch (BiometricInsertException ex) {
                throw new BiometricServiceInsertException("Error adding biometric.", ex);
            } catch (Exception ex) {
                throw new BiometricServiceException("An unexpected error occurred in BiometricService.", ex);
            }
        }

        /// <summary>
        /// Updates an existing Biometric entity.
        /// </summary>
        /// <param name="biometricToUpdate">The Biometric entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(Biometric biometricToUpdate) {
            try {
                repository.Update(biometricToUpdate);
            } catch (BiometricUpdateException ex) {
                throw new BiometricServiceUpdateException("Error updating biometric.", ex);
            } catch (Exception ex) {
                throw new BiometricServiceException("An unexpected error occurred in BiometricService.", ex);
            }
        }

        /// <summary>
        /// Deletes a Biometric entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the Biometric entity to be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                repository.Delete(id);
            } catch (BiometricDeleteException ex) {
                throw new BiometricServiceDeleteException("Error deleting biometric.", ex);
            } catch (Exception ex) {
                throw new BiometricServiceException("An unexpected error occurred in BiometricService.", ex);
            }
        }
    }
}
