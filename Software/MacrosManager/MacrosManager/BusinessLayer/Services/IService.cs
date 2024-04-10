using System;
using System.Collections.Generic;

namespace BusinessLayer.Services {
    /// <summary>
    /// Interface for defining basic CRUD operations for entities.
    /// </summary>
    /// <typeparam name="TEntity">The type of entity managed by the service.</typeparam>
    /// <author>dsrecec20</author>
    public interface IService<TEntity> {
        /// <summary>
        /// Retrieves all entities of the specified type.
        /// </summary>
        /// <returns>A list of entities.</returns>
        /// <author>dsrecec20</author>
        List<TEntity> GetAll();

        /// <summary>
        /// Adds a new entity to the data store.
        /// </summary>
        /// <param name="entity">The entity to be added.</param>
        /// <author>dsrecec20</author>
        void Add(TEntity entity);

        /// <summary>
        /// Updates an existing entity in the data store.
        /// </summary>
        /// <param name="entity">The entity to be updated.</param>
        /// <author>dsrecec20</author>
        void Update(TEntity entity);

        /// <summary>
        /// Deletes an entity from the data store based on its ID.
        /// </summary>
        /// <param name="id">The ID of the entity to be deleted.</param>
        /// <author>dsrecec20</author>
        void Delete(int id);
    }
}

