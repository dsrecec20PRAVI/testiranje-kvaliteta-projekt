using BusinessLayer.Exceptions;
using DataLayer.Exceptions;
using DataLayer.Indexes;
using DataLayer.Repositories;
using DataLayer;
using EntityLayer.Singletons;
using System.Collections.Generic;
using System;
using System.Data.Entity;

namespace BusinessLayer.Services {
    /// <summary>
    /// Service class for managing operations related to BiometricsLog entities.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsLogsService : IService<BiometricsLog> {
        private readonly IBiometricsLogsRepository repository;

        /// <summary>
        /// Initializes a new instance of the BiometricsLogsService class.
        /// </summary>
        /// <author>dsrecec20</author>
        public BiometricsLogsService() {
            repository = new BiometricsLogsRepository();
        }
        public BiometricsLogsService(IBiometricsLogsRepository repository) {
            this.repository = repository;
        }
        /// <summary>
        /// Retrieves all BiometricsLog entities.
        /// </summary>
        /// <returns>A list of BiometricsLog entities.</returns>
        /// <author>dsrecec20</author>
        public List<BiometricsLog> GetAll() {
            try {
                return (List<BiometricsLog>)repository.GetAll();
            } catch (BiometricsLogsServiceRetrieveException ex) {
                throw new BiometricsLogsServiceRetrieveException("Error retrieving biometrics logs.", ex);
            } catch (Exception ex) {
                throw new BiometricsLogsServiceException("An unexpected error occurred in BiometricsLogsService.", ex);
            }
        }
        /// <summary>
        /// It calls upon the method in BiometricsLogRepository which just finds the biometrics log by the id of the user given
        /// </summary>
        /// <param name="id"></param>
        /// <author>Duje Blažević</author>
        /// <exception cref="BiometricsLogsServiceRetrieveException"></exception>
        /// <exception cref="BiometricsLogsServiceException"></exception>
        public List<BiometricsLog> GetAllFromUser(int id)
        {
            try
            {
                return repository.GetBiometricsLogByUserId(id);
            }
            catch (BiometricsLogsServiceRetrieveException ex)
            {
                throw new BiometricsLogsServiceRetrieveException("Error retrieving biometrics logs.", ex);
            }
            catch (Exception ex)
            {
                throw new BiometricsLogsServiceException("An unexpected error occurred in BiometricsLogsService.", ex);
            }
        }

        /// <summary>
        /// Retrieves all BiometricsLog entities, including additional details.
        /// </summary>
        /// <returns>A list of BiometricsLog entities with extended information.</returns>
        /// <author>dsrecec20</author>
        public List<BiometricsLog> GetAllBiometricsLogs() {
            try {
                return repository.GetAllBiometricsLogs();
            } catch (BiometricsLogsServiceRetrieveException ex) {
                throw new BiometricsLogsServiceRetrieveException("Error retrieving biometrics logs.", ex);
            } catch (Exception ex) {
                throw new BiometricsLogsServiceException("An unexpected error occurred in BiometricsLogsService.", ex);
            }
        }

        /// <summary>
        /// Adds a new BiometricsLog entity.
        /// </summary>
        /// <param name="newBiometricsLog">The BiometricsLog entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(BiometricsLog newBiometricsLog) {
            try {
                repository.Add(newBiometricsLog);
            } catch (BiometricsLogInsertException ex) {
                throw new BiometricsLogsServiceInsertException("Error adding biometrics log.", ex);
            } catch (Exception ex) {
                throw new BiometricsLogsServiceException("An unexpected error occurred in BiometricsLogsService.", ex);
            }
        }

        /// <summary>
        /// Updates an existing BiometricsLog entity.
        /// </summary>
        /// <param name="biometricsLogToUpdate">The BiometricsLog entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(BiometricsLog biometricsLogToUpdate) {
            try {
                repository.Update(biometricsLogToUpdate);
            } catch (BiometricsLogUpdateException ex) {
                throw new BiometricsLogsServiceUpdateException("Error updating biometrics log.", ex);
            } catch (Exception ex) {
                throw new BiometricsLogsServiceException("An unexpected error occurred in BiometricsLogsService.", ex);
            }
        }

        /// <summary>
        /// Deletes a BiometricsLog entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the BiometricsLog entity to be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                repository.Delete(id);
            } catch (BiometricsLogDeleteException ex) {
                throw new BiometricsLogsServiceDeleteException("Error deleting biometrics log.", ex);
            } catch (Exception ex) {
                throw new BiometricsLogsServiceException("An unexpected error occurred in BiometricsLogsService.", ex);
            }
        }

        /// <summary>
        /// Logs a specific amount for a given Biometric entity.
        /// </summary>
        /// <param name="amount">The amount to be logged.</param>
        /// <param name="biometric">The Biometric entity associated with the log.</param>
        public void LogAmount(double amount, Biometric biometric) {
            var id = 13;
            if (!(amount > 10000)) {
                id = LoggedUserSingleton.Instance.User.id;
            }
            BiometricsLog log = new BiometricsLog {
                idUser = id,
                date = DateTime.Now,
                value = (decimal)amount,
                idBiometrics = biometric.id,
            };

            Add(log);
        }

        public List<BiometricsLog> GetLogsByBiometric(Biometric biometric)
        {
            try
            {
                return repository.GetByBiometric(biometric, LoggedUserSingleton.Instance.User);
            }
            catch (BiometricsLogsServiceRetrieveException ex)
            {
                throw new BiometricsLogsServiceRetrieveException("Error retrieving biometrics logs.", ex);
            }
            catch (Exception ex)
            {
                throw new BiometricsLogsServiceException("An unexpected error occurred in BiometricsLogsService.", ex);
            }
        }
    }
}
