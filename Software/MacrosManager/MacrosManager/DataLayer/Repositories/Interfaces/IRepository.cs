using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories {
    /// <summary>
    /// Generic repository interface defining basic CRUD operations for entities.
    /// </summary>
    /// <typeparam name="TEntity">The type of entity managed by the repository.</typeparam>
    /// <author>dsrecec20</author>
    public interface IRepository<TEntity> {
        /// <summary>
        /// Adds a new entity to the repository.
        /// </summary>
        /// <param name="entity">The entity to be added.</param>
        /// <author>dsrecec20</author>
        void Add(TEntity entity);

        /// <summary>
        /// Retrieves an entity by its ID from the repository.
        /// </summary>
        /// <param name="id">The ID of the entity to retrieve.</param>
        /// <returns>The entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        TEntity GetById(int id);

        /// <summary>
        /// Retrieves all entities from the repository.
        /// </summary>
        /// <returns>A collection of all entities.</returns>
        /// <author>dsrecec20</author>
        IEnumerable<TEntity> GetAll();

        /// <summary>
        /// Updates an existing entity in the repository.
        /// </summary>
        /// <param name="entity">The entity to be updated.</param>
        /// <author>dsrecec20</author>
        void Update(TEntity entity);

        /// <summary>
        /// Deletes an entity by its ID from the repository.
        /// </summary>
        /// <param name="id">The ID of the entity to delete.</param>
        /// <author>dsrecec20</author>
        void Delete(int id);
    }
}
