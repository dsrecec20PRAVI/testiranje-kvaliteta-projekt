using DataLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLayer.Exceptions;
using DataLayer.Exceptions;
using DataLayer;
using EntityLayer.Singletons;
using System.Data.Entity;
using System.Threading.Tasks;
using System.Globalization;

namespace BusinessLayer.Services {
    /// <summary>
    /// Service class for managing operations related to IntakeLog entities.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeLogService : IService<IntakeLog> {
        private readonly IIntakeLogRepository repository;

        /// <summary>
        /// Initializes a new instance of the IntakeLogService class.
        /// </summary>
        /// <author>dsrecec20</author>
        public IntakeLogService() {
            repository = new IntakeLogRepository();
        }
        public IntakeLogService(IIntakeLogRepository repository) {
            this.repository = repository;
        }

        public void AddRange(List<IntakeLog> intakeLogs) {
            try {
                repository.AddRange(intakeLogs);
            } catch (IntakeLogException ex) {
                throw new IntakeLogInsertException("Error inserting intake logs.", ex);
            } catch (Exception ex) {
                throw new IntakeLogInsertException("An unexpected error occurred in IntakeLogService.", ex);
            }
        }

        /// <summary>
        /// Retrieves all IntakeLog entities.
        /// </summary>
        /// <returns>A list of IntakeLog entities.</returns>
        /// <author>dsrecec20</author>
        public List<IntakeLog> GetAll() {
            try {
                return repository.GetAll().ToList();
            } catch (IntakeLogException ex) {
                throw new IntakeLogServiceException("Error retrieving intake logs.", ex);
            } catch (Exception ex) {
                throw new IntakeLogServiceException("An unexpected error occurred in IntakeLogService.", ex);
            }
        }

        /// <summary>
        /// Retrieves all IntakeLog entities.
        /// </summary>
        /// <returns>A list of IntakeLog entities.</returns>
        /// <author>dsrecec20</author>
        public List<IntakeLog> GetAllIntakeLogs() {
            try {
                return repository.GetAllIntakeLogs();
            } catch (IntakeLogException ex) {
                throw new IntakeLogServiceException("Error retrieving intake logs.", ex);
            } catch (Exception ex) {
                throw new IntakeLogServiceException("An unexpected error occurred in IntakeLogService.", ex);
            }
        }

        /// <summary>
        /// Adds a new IntakeLog entity.
        /// </summary>
        /// <param name="newIntakeLog">The IntakeLog entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(IntakeLog newIntakeLog) {
            try {
                repository.Add(newIntakeLog);
            } catch (IntakeLogInsertException ex) {
                throw new IntakeLogServiceInsertException("Error adding intake log.", ex);
            } catch (Exception ex) {
                throw new IntakeLogServiceException("An unexpected error occurred in IntakeLogService.", ex);
            }
        }

        /// <summary>
        /// Updates an existing IntakeLog entity.
        /// </summary>
        /// <param name="intakeLogToUpdate">The IntakeLog entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(IntakeLog intakeLogToUpdate) {
            try {
                repository.Update(intakeLogToUpdate);
            } catch (IntakeLogUpdateException ex) {
                throw new IntakeLogServiceUpdateException("Error updating intake log.", ex);
            } catch (Exception ex) {
                throw new IntakeLogServiceException("An unexpected error occurred in IntakeLogService.", ex);
            }
        }

        /// <summary>
        /// Deletes an IntakeLog entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the IntakeLog entity to be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                repository.Delete(id);
            } catch (IntakeLogDeleteException ex) {
                throw new IntakeLogServiceDeleteException("Error deleting intake log.", ex);
            } catch (Exception ex) {
                throw new IntakeLogServiceException("An unexpected error occurred in IntakeLogService.", ex);
            }
        }

        /// <summary>
        /// Retrieves all IntakeLog entities associated with a TrackedItem for the logged-in user.
        /// </summary>
        /// <param name="trackedItem">The TrackedItem entity for which IntakeLogs are retrieved.</param>
        /// <returns>A list of IntakeLog entities for the specified TrackedItem.</returns>
        /// <author>dsrecec20</author>
        public List<IntakeLog> GetAllByTrackedItem(TrackedItem trackedItem) {
            try {
                return repository.GetAllByTrackedItem(trackedItem, LoggedUserSingleton.Instance.User);
            } catch (IntakeLogException ex) {
                throw new IntakeLogServiceException("Error retrieving intake logs.", ex);
            } catch (Exception ex) {
                throw new IntakeLogServiceException("An unexpected error occurred in IntakeLogService.", ex);
            }
        }
        /// Author: mcrnolatec
        public List<IntakeLog> GetAllByCurrentDateAndUserIdAndTrackedItemId(DateTime date, int userId, int trackedItemId)
        {
            try
            {
                return repository.GetAllByCurrentDateAndUserIdAndTrackedItemId(date, userId, trackedItemId);
            } catch (IntakeLogException ex)
            {
                throw new IntakeLogServiceException("Error retrieving intake logs.", ex);
            } catch (Exception ex)
            {
                throw new IntakeLogServiceException("An unexpected error occurred in IntakeLogService.", ex);
            }
        }

        public List<IntakeLog> GetIntakeLogsByDate(string validDate) {
            DateTime parsedDate;
            try {
                List<IntakeLog> logs = (List<IntakeLog>)repository.GetAll();
                if (!DateTime.TryParseExact(validDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate)) {
                    throw new ArgumentException("The date parameter is not in the correct format. Expected format: yyyy-MM-dd.", nameof(validDate));
                }
                List<IntakeLog> result = new List<IntakeLog>();
                foreach(var log in logs) {
                    if(Equals(parsedDate.ToString(), log.intakeTime.Date.ToString())) {
                        result.Add(log);
                    }
                }
                return result;

            } catch(IntakeLogException ex) {
                throw new IntakeLogServiceException("Error retrieving intake logs.", ex);
            }
        }
    }
}

