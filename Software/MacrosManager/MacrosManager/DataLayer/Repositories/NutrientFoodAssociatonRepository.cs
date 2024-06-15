using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Exceptions;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to nutrient-food associations in the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class NutrientFoodAssociationRepository : INutrientFoodAssociationRepository {
        /// <summary>
        /// Adds a new nutrient-food association to the database.
        /// </summary>
        /// <param name="entity">The nutrient-food association to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(NutrientFoodAssociation entity) {
            try {
                using (var context = new MyAppModel()) {
                    context.NutrientFoodAssociations.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new NutrientFoodAssociationInsertException("Failed to add nutrient-food association.", ex);
            }
        }

        /// <summary>
        /// Adds a range of nutrient-food associations to the database.
        /// </summary>
        /// <param name="entities">The list of nutrient-food associations to be added.</param>
        /// <author>dsrecec20</author>
        public void AddRange(List<NutrientFoodAssociation> entities) {
            try {
                using (var context = new MyAppModel()) {
                    context.NutrientFoodAssociations.AddRange(entities);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new NutrientFoodAssociationInsertException("Failed to add nutrient-food associations.", ex);
            }
        }

        /// <summary>
        /// Retrieves a nutrient-food association by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the nutrient-food association to retrieve.</param>
        /// <returns>The nutrient-food association with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociation GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.NutrientFoodAssociations
                        .AsEnumerable()
                        .FirstOrDefault(x => x.idFood == id);
                }
            } catch (Exception ex) {
                throw new NutrientFoodAssociationException("Failed to retrieve nutrient-food association by ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves a nutrient-food association by food ID and tracked item ID from the database.
        /// </summary>
        /// <param name="idFood">The ID of the food.</param>
        /// <param name="idTrackedItem">The ID of the tracked item.</param>
        /// <returns>The nutrient-food association with the specified food ID and tracked item ID.</returns>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociation GetByIdFoodAndIdTrackedItem(int idFood, int idTrackedItem) {
            try {
                using (var context = new MyAppModel()) {
                    return context.NutrientFoodAssociations
                        .Where(x => x.idFood == idFood && x.idTrackedItem == idTrackedItem)
                        .FirstOrDefault();
                }
            } catch (Exception ex) {
                throw new NutrientFoodAssociationException("Failed to retrieve nutrient-food association by IdFood and IdNutrient.", ex);
            }
        }

        /// <summary>
        /// Retrieves all nutrient-food associations from the database.
        /// </summary>
        /// <returns>A collection of all nutrient-food associations.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<NutrientFoodAssociation> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.NutrientFoodAssociations.ToList();
                }
            } catch (Exception ex) {
                throw new NutrientFoodAssociationException("Failed to retrieve all nutrient-food associations.", ex);
            }
        }

        /// <summary>
        /// Updates an existing nutrient-food association in the database.
        /// </summary>
        /// <param name="entity">The nutrient-food association to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(NutrientFoodAssociation entity) {
            try {
                using (var context = new MyAppModel()) {
                    var existingEntity = context.NutrientFoodAssociations
                        .FirstOrDefault(x => x.idFood == entity.idFood && x.idTrackedItem == entity.idTrackedItem);

                    if (existingEntity != null) {
                        existingEntity.amount = entity.amount;
                        context.SaveChanges();
                    }
                    else{
                        throw new NutrientFoodAssociationUpdateException("Failed to update nutrient-food association.");
                    }
                }
            } catch (Exception ex) {
                throw new NutrientFoodAssociationUpdateException("Failed to update nutrient-food association.", ex);
            }
        }

        /// <summary>
        /// Deletes all nutrient-food associations for a given food ID from the database.
        /// </summary>
        /// <param name="id">The ID of the food for which associations should be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var associationsToDelete = context.NutrientFoodAssociations
                        .Where(x => x.idFood == id)
                        .ToList();

                    if (associationsToDelete.Any()) {
                        context.NutrientFoodAssociations.RemoveRange(associationsToDelete);
                        context.SaveChanges();
                    } else {
                        throw new NutrientFoodAssociationDeleteException("Failed to delete nutrient-food associations.");
                    }
                }
            } catch (Exception ex) {
                throw new NutrientFoodAssociationDeleteException("Failed to delete nutrient-food associations.", ex);
            }
        }

        /// <summary>
        /// Deletes a single nutrient-food association by food ID and tracked item ID from the database.
        /// </summary>
        /// <param name="idFood">The ID of the food.</param>
        /// <param name="idTrackedItem">The ID of the tracked item.</param>
        /// <author>dsrecec20</author>
        public void DeleteASingleAssociation(int idFood, int idTrackedItem) {
            try {
                using (var context = new MyAppModel()) {
                    var associationToDelete = context.NutrientFoodAssociations
                        .FirstOrDefault(x => x.idFood == idFood && x.idTrackedItem == idTrackedItem);

                    if (associationToDelete != null) {
                        context.NutrientFoodAssociations.Remove(associationToDelete);
                        context.SaveChanges();
                    }
                }
            } catch (Exception ex) {
                throw new NutrientFoodAssociationDeleteException("Failed to delete nutrient-food associations.", ex);
            }
        }
    }
}
