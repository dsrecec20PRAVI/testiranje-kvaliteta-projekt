using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using EntityLayer.Cash;
using EntityLayer.Singletons.Cache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer {
    /// <summary>
    /// Service class for managing operations related to Food entities.
    /// </summary>
    /// <author>dsrecec20</author>
    public class FoodService : IService<Food> {
        private readonly IFoodRepository repository;
        private readonly ICacheable<Food> foodCache;

        /// <summary>
        /// Initializes a new instance of the FoodService class.
        /// </summary>
        /// <author>dsrecec20</author>
        public FoodService() {
            repository = new FoodRepository();
            foodCache = CacheableService.Instance.GetCache<Food>();
        }

        public FoodService(IFoodRepository repository, ICacheable<Food> foodCache) 
        {
            this.repository = repository;
            this.foodCache = foodCache;
        }

        /// <summary>
        /// Retrieves all foods based on a specified filter.
        /// </summary>
        /// <param name="filter">The filter criteria for retrieving foods.</param>
        /// <returns>A list of Food entities matching the specified filter.</returns>
        /// <author>dsrecec20</author>
        public List<Food> GetAllFoodsByFilter(string filter) {
            try
            {
                return repository.GetFoodsByFilter(filter);
            }
            catch (FoodException ex)
            {
                throw new FoodServiceRetrieveException("Error retrieving foods.", ex);
            }
            catch (Exception ex)
            {
                throw new FoodServiceException("An unexpected error occurred in FoodService.", ex);
            }
        }

        /// <summary>
        /// Retrieves all Food entities.
        /// </summary>
        /// <returns>A list of Food entities.</returns>
        /// <author>dsrecec20</author>
        public List<Food> GetAll() {
            try {
                return (List<Food>)repository.GetAll();
            } catch (FoodException ex) {
                throw new FoodServiceRetrieveException("Error retrieving foods.", ex);
            } catch (Exception ex) {
                throw new FoodServiceException("An unexpected error occurred in FoodService.", ex);
            }
        }

        /// <summary>
        /// Retrieves a specific Food entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the Food entity to retrieve.</param>
        /// <returns>The Food entity.</returns>
        /// <author>dsrecec20</author>
        public Food Get(int id) {
            try {
                return repository.GetById(id);
            } catch (FoodException ex) {
                throw new FoodServiceRetrieveException("Error retrieving foods.", ex);
            } catch (Exception ex) {
                throw new FoodServiceException("An unexpected error occurred in FoodService.", ex);
            }
        }

        /// <summary>
        /// Adds a new Food entity.
        /// </summary>
        /// <param name="newFood">The Food entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(Food newFood) 
        {
            try {
                repository.Add(newFood);
            } catch (FoodInsertException ex) {
                throw new FoodServiceInsertException("Error adding food.", ex);
            } catch (Exception ex) {
                throw new FoodServiceException("An unexpected error occurred in FoodService.", ex);
            }
        }

        /// <summary>
        /// Updates an existing Food entity.
        /// </summary>
        /// <param name="foodToUpdate">The Food entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(Food foodToUpdate) {
            try {
                repository.Update(foodToUpdate);
            } catch (FoodUpdateException ex) {
                throw new FoodServiceUpdateException("Error updating food.", ex);
            } catch (Exception ex) {
                throw new FoodServiceException("An unexpected error occurred in FoodService.", ex);
            }
        }

        /// <summary>
        /// Deletes a Food entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the Food entity to be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                repository.Delete(id);
            } catch (FoodDeleteException ex) {
                throw new FoodServiceDeleteException("Error deleting food.", ex);
            } catch (Exception ex) {
                throw new FoodServiceException("An unexpected error occurred in FoodService.", ex);
            }
        }

        /// <summary>
        /// Checks if a food with the specified name already exists.
        /// </summary>
        /// <param name="foodName">The name of the food to check for existence.</param>
        /// <returns>True if the food exists; otherwise, false.</returns>
        public bool Exists(string foodName) {
            try {
                return repository.Exists(foodName);
            } catch (FoodException ex) {
                throw new FoodServiceDeleteException("Error deleting food.", ex);
            } catch (Exception ex) {
                throw new FoodServiceException("An unexpected error occurred in FoodService.", ex);
            }
        }

        //=============================================
        //Cache related

        /// <summary>
        /// Retrieves the first entry of cached Food entities.
        /// </summary>
        /// <returns>A list containing the first entry of cached Food entities.</returns>
        /// <author>dsrecec20</author>
        public List<Food> GetFirstEntryOfCachedFood() {
            if (foodCache.TryGetCachedData(out var cachedFoods)) {
                List<Food> foods = new List<Food> {
                    cachedFoods
                };
                return foods;
            } else {
                var foods = (List<Food>)repository.GetAll();

                foodCache.AddItems(foods);
                return foods;
            }
        }

        /// <summary>
        /// Caches a list of Food entities.
        /// </summary>
        /// <param name="foods">The list of Food entities to be cached.</param>
        /// <author>dsrecec20</author>
        public void CacheFoods(List<Food> foods) {
            foreach (var food in foods) {
                foodCache.AddItem(food);
            }
        }
    }
}