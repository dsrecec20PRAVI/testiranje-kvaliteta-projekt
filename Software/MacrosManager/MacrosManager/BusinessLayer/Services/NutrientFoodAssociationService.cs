using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLayer.Exceptions;
using DataLayer.Repositories;
using DataLayer;
using DataLayer.Exceptions;

namespace BusinessLayer.Services {
    /// <summary>
    /// Service class for managing operations related to NutrientFoodAssociation entities.
    /// </summary>
    /// <author>dsrecec20</author>
    public class NutrientFoodAssociationService : IService<NutrientFoodAssociation> {
        private readonly INutrientFoodAssociationRepository repository;

        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationService class.
        /// </summary>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationService() {
            repository = new NutrientFoodAssociationRepository();
        }

        public NutrientFoodAssociationService(INutrientFoodAssociationRepository repository) {
            this.repository = repository;
        }

        /// <summary>
        /// Retrieves all NutrientFoodAssociation entities.
        /// </summary>
        /// <returns>A list of NutrientFoodAssociation entities.</returns>
        /// <author>dsrecec20</author>
        public List<NutrientFoodAssociation> GetAll() {
            try {
                return repository.GetAll().ToList();
            } catch (NutrientFoodAssociationException ex) {
                throw new NutrientFoodAssociationServiceRetrieveException("Error retrieving nutrient-food associations.", ex);
            } catch (Exception ex) {
                throw new NutrientFoodAssociationServiceException("An unexpected error occurred in NutrientFoodAssociationService.", ex);
            }
        }

        /// <summary>
        /// Adds a new NutrientFoodAssociation entity.
        /// </summary>
        /// <param name="newAssociation">The NutrientFoodAssociation entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(NutrientFoodAssociation newAssociation) {
            try {
                repository.Add(newAssociation);
            } catch (NutrientFoodAssociationInsertException ex) {
                throw new NutrientFoodAssociationServiceInsertException("Error adding nutrient-food association.", ex);
            } catch (Exception ex) {
                throw new NutrientFoodAssociationServiceException("An unexpected error occurred in NutrientFoodAssociationService.", ex);
            }
        }

        /// <summary>
        /// Updates an existing NutrientFoodAssociation entity.
        /// </summary>
        /// <param name="associationToUpdate">The NutrientFoodAssociation entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(NutrientFoodAssociation associationToUpdate) {
            try {
                repository.Update(associationToUpdate);
            } catch (NutrientFoodAssociationUpdateException ex) {
                throw new NutrientFoodAssociationServiceUpdateException("Error updating nutrient-food association.", ex);
            } catch (Exception ex) {
                throw new NutrientFoodAssociationServiceException("An unexpected error occurred in NutrientFoodAssociationService.", ex);
            }
        }

        /// <summary>
        /// Deletes a NutrientFoodAssociation entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the NutrientFoodAssociation entity to be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                repository.Delete(id);
            } catch (NutrientFoodAssociationDeleteException ex) {
                throw new NutrientFoodAssociationServiceDeleteException("Error deleting nutrient-food association.", ex);
            } catch (Exception ex) {
                throw new NutrientFoodAssociationServiceException("An unexpected error occurred in NutrientFoodAssociationService.", ex);
            }
        }

        /// <summary>
        /// Adds a range of NutrientFoodAssociation entities.
        /// </summary>
        /// <param name="newAssociations">The list of NutrientFoodAssociation entities to be added.</param>
        /// <author>dsrecec20</author>
        public void AddRange(List<NutrientFoodAssociation> newAssociations) {
            try {
                repository.AddRange(newAssociations);
            } catch (NutrientFoodAssociationInsertException ex) {
                throw new NutrientFoodAssociationServiceInsertException("Error adding nutrient-food associations.", ex);
            } catch (Exception ex) {
                throw new NutrientFoodAssociationServiceException("An unexpected error occurred in NutrientFoodAssociationService.", ex);
            }
        }
    }
}
