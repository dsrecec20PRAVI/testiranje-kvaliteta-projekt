using DataLayer.Repositories;
using System;
using System.Collections.Generic;
using BusinessLayer.Exceptions;
using DataLayer.Exceptions;
using DataLayer;

namespace BusinessLayer.Services {
    /// <summary>
    /// Service class for managing operations related to MeasuringUnit entities.
    /// </summary>
    /// <author>dsrecec20</author>
    public class MeasuringUnitService : IService<MeasuringUnit> {
        private IMeasuringUnitRepository repository;

        /// <summary>
        /// Initializes a new instance of the MeasuringUnitService class.
        /// </summary>
        /// <author>dsrecec20</author>
        public MeasuringUnitService() {
            this.repository = new MeasuringUnitRepository();
        }
        public MeasuringUnitService(IMeasuringUnitRepository repository)
        {
            this.repository = repository;
        }

        /// <summary>
        /// Retrieves all MeasuringUnit entities.
        /// </summary>
        /// <returns>A list of MeasuringUnit entities.</returns>
        /// <author>dsrecec20</author>
        public List<MeasuringUnit> GetAll() {
            try {
                return (List<MeasuringUnit>)repository.GetAll();
            } catch (MeasuringUnitException ex) {
                throw new MeasuringUnitServiceRetrieveException("Error retrieving measuring units.", ex);
            } catch (Exception ex) {
                throw new MeasuringUnitServiceException("An unexpected error occurred in MeasuringUnitService.", ex);
            }
        }

        /// <summary>
        /// Retrieves a MeasuringUnit entity by its ID.
        /// </summary>
        /// <param name="idMeasuringUnit">The ID of the MeasuringUnit entity to retrieve.</param>
        /// <returns>The MeasuringUnit entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public MeasuringUnit Get(int idMeasuringUnit) {
            try {
                return repository.GetById(idMeasuringUnit);
            } catch (MeasuringUnitException ex) {
                throw new MeasuringUnitServiceRetrieveException("Error retrieving measuring unit.", ex);
            } catch (Exception ex) {
                throw new MeasuringUnitServiceException("An unexpected error occurred in MeasuringUnitService.", ex);
            }
        }

        /// <summary>
        /// Adds a new MeasuringUnit entity.
        /// </summary>
        /// <param name="newMeasuringUnit">The MeasuringUnit entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(MeasuringUnit newMeasuringUnit) {
            try {
                repository.Add(newMeasuringUnit);
            } catch (MeasuringUnitInsertException ex) {
                throw new MeasuringUnitServiceInsertException("Error adding measuring unit.", ex);
            } catch (Exception ex) {
                throw new MeasuringUnitServiceException("An unexpected error occurred in MeasuringUnitService.", ex);
            }
        }

        /// <summary>
        /// Updates an existing MeasuringUnit entity.
        /// </summary>
        /// <param name="measuringUnitToUpdate">The MeasuringUnit entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(MeasuringUnit measuringUnitToUpdate) {
            try {
                repository.Update(measuringUnitToUpdate);
            } catch (MeasuringUnitUpdateException ex) {
                throw new MeasuringUnitServiceUpdateException("Error updating measuring unit.", ex);
            } catch (Exception ex) {
                throw new MeasuringUnitServiceException("An unexpected error occurred in MeasuringUnitService.", ex);
            }
        }

        /// <summary>
        /// Deletes a MeasuringUnit entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the MeasuringUnit entity to be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                repository.Delete(id);
            } catch (MeasuringUnitDeleteException ex) {
                throw new MeasuringUnitServiceDeleteException("Error deleting measuring unit.", ex);
            } catch (Exception ex) {
                throw new MeasuringUnitServiceException("An unexpected error occurred in MeasuringUnitService.", ex);
            }
        }
    }
}

