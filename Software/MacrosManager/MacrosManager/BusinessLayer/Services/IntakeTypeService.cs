using System;
using System.Collections.Generic;
using BusinessLayer.Exceptions;
using DataLayer.Repositories;
using DataLayer;
using DataLayer.Exceptions;

namespace BusinessLayer.Services {
    /// <summary>
    /// Service class for managing operations related to IntakeType entities.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeTypeService : IService<IntakeType> {
        private IIntakeTypeRepository repository;

        /// <summary>
        /// Initializes a new instance of the IntakeTypeService class.
        /// </summary>
        /// <author>dsrecec20</author>
        public IntakeTypeService() {
            repository = new IntakeTypeRepository();
        }

        public IntakeTypeService(IIntakeTypeRepository repository) {
            this.repository = repository;
        }

        /// <summary>
        /// Retrieves all IntakeType entities.
        /// </summary>
        /// <returns>A list of IntakeType entities.</returns>
        /// <author>dsrecec20</author>
        public List<IntakeType> GetAll() {
            try {
                return (List<IntakeType>)repository.GetAll();
            } catch (IntakeTypeException ex) {
                throw new IntakeTypeServiceRetrieveException("Error retrieving intake types.", ex);
            } catch (Exception ex) {
                throw new IntakeTypeServiceException("An unexpected error occurred in IntakeTypeService.", ex);
            }
        }

        /// <summary>
        /// Retrieves an IntakeType entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the IntakeType entity to retrieve.</param>
        /// <returns>The IntakeType entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public IntakeType Get(int id) {
            try {
                return repository.GetById(id);
            } catch (IntakeTypeException ex) {
                throw new IntakeTypeServiceRetrieveException("Error retrieving intake type.", ex);
            } catch (Exception ex) {
                throw new IntakeTypeServiceException("An unexpected error occurred in IntakeTypeService.", ex);
            }
        }

        /// <summary>
        /// Adds a new IntakeType entity.
        /// </summary>
        /// <param name="newIntakeType">The IntakeType entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(IntakeType newIntakeType) {
            try {
                repository.Add(newIntakeType);
            } catch (IntakeTypeInsertException ex) {
                throw new IntakeTypeServiceInsertException("Error adding intake type.", ex);
            } catch (Exception ex) {
                throw new IntakeTypeServiceException("An unexpected error occurred in IntakeTypeService.", ex);
            }
        }

        /// <summary>
        /// Updates an existing IntakeType entity.
        /// </summary>
        /// <param name="intakeTypeToUpdate">The IntakeType entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(IntakeType intakeTypeToUpdate) {
            try {
                repository.Update(intakeTypeToUpdate);
            } catch (IntakeTypeUpdateException ex) {
                throw new IntakeTypeServiceUpdateException("Error updating intake type.", ex);
            } catch (Exception ex) {
                throw new IntakeTypeServiceException("An unexpected error occurred in IntakeTypeService.", ex);
            }
        }

        /// <summary>
        /// Deletes an IntakeType entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the IntakeType entity to be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                repository.Delete(id);
            } catch (IntakeTypeDeleteException ex) {
                throw new IntakeTypeServiceDeleteException("Error deleting intake type.", ex);
            } catch (Exception ex) {
                throw new IntakeTypeServiceException("An unexpected error occurred in IntakeTypeService.", ex);
            }
        }
    }
}

