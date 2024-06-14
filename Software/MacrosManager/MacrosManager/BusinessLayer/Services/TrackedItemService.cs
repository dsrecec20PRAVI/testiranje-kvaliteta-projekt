using System;
using System.Collections.Generic;
using BusinessLayer.Exceptions;
using DataLayer.Repositories;
using DataLayer;
using DataLayer.Exceptions;

namespace BusinessLayer.Services {
    /// <summary>
    /// Provides services for managing tracked items.
    /// </summary>
    /// <author>dsrecec20</author>
    public class TrackedItemService : IService<TrackedItem> {
        private ITrackedItemRepository repository;

        /// <summary>
        /// Initializes a new instance of the TrackedItemService class.
        /// </summary>
        /// <author>dsrecec20</author>
        public TrackedItemService() {
            this.repository = new TrackedItemRepository();
        }
        public TrackedItemService(ITrackedItemRepository repository)
        {
            this.repository = repository;
        }

        /// <summary>
        /// Gets all tracked items.
        /// </summary>
        /// <returns>A list of tracked items.</returns>
        /// <author>dsrecec20</author>
        public List<TrackedItem> GetAll() {
            try {
                return (List<TrackedItem>)repository.GetAll();
            } catch (TrackedItemException ex) {
                throw new TrackedItemServiceRetrieveException("Error retrieving tracked items.", ex);
            } catch (Exception ex) {
                throw new TrackedItemServiceException("An unexpected error occurred in TrackedItemService.", ex);
            }
        }

        /// <summary>
        /// Gets a tracked item by its ID.
        /// </summary>
        /// <param name="id">The ID of the tracked item.</param>
        /// <returns>The tracked item with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public TrackedItem Get(int id) {
            try {
                return repository.GetById(id);
            } catch (TrackedItemException ex) {
                throw new TrackedItemServiceRetrieveException("Error retrieving tracked items.", ex);
            } catch (Exception ex) {
                throw new TrackedItemServiceException("An unexpected error occurred in TrackedItemService.", ex);
            }
        }

        /// <summary>
        /// Adds a new tracked item.
        /// </summary>
        /// <param name="newTrackedItem">The tracked item to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(TrackedItem newTrackedItem) {
            try {
                repository.Add(newTrackedItem);
            } catch (TrackedItemInsertException ex) {
                throw new TrackedItemServiceInsertException("Error adding tracked item.", ex);
            } catch (Exception ex) {
                throw new TrackedItemServiceException("An unexpected error occurred in TrackedItemService.", ex);
            }
        }

        /// <summary>
        /// Updates an existing tracked item.
        /// </summary>
        /// <param name="trackedItemToUpdate">The tracked item with updated information.</param>
        /// <author>dsrecec20</author>
        public void Update(TrackedItem trackedItemToUpdate) {
            try {
                repository.Update(trackedItemToUpdate);
            } catch (TrackedItemUpdateException ex) {
                throw new TrackedItemServiceUpdateException("Error updating tracked item.", ex);
            } catch (Exception ex) {
                throw new TrackedItemServiceException("An unexpected error occurred in TrackedItemService.", ex);
            }
        }

        /// <summary>
        /// Deletes a tracked item by its ID.
        /// </summary>
        /// <param name="id">The ID of the tracked item to be deleted.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                repository.Delete(id);
            } catch (TrackedItemDeleteException ex) {
                throw new TrackedItemServiceDeleteException("Error deleting tracked item.", ex);
            } catch (Exception ex) {
                throw new TrackedItemServiceException("An unexpected error occurred in TrackedItemService.", ex);
            }
        }
    }
}
