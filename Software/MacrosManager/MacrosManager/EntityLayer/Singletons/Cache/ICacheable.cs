using System;
using System.Collections.Generic;

namespace EntityLayer.Cash {
    /// <summary>
    /// Definition of the ICacheable interface. This generic interface
    /// encapsulates basic caching operations such as getting cached items,
    ///  adding items to the cache, and clearing the entire cache.
    /// </summary>
    /// Author: dsrecec20
    /// <typeparam name="T">Type of items to be cached.</typeparam>
    public interface ICacheable<T> {
        /// <summary>
        /// Gets the list of cached items.
        /// </summary>
        List<T> CachedItems { get; }

        /// <summary>
        /// Adds an item to the cache.
        /// </summary>
        /// <param name="item">Item to be added to the cache.</param>
        void AddItem(T item);

        /// <summary>
        /// Adds an items to the cache.
        /// </summary>
        /// <param name="items">Items to be added to the cache.</param>
        void AddItems(IEnumerable<T> items);


        /// <summary>
        /// Clears the entire cache.
        /// </summary>
        void ClearCache();

        /// <summary>
        /// Tries to retrieve the cached data and returns true if successful.
        /// </summary>
        /// <param name="cachedData">The cached data if available.</param>
        /// <returns>True if the data is found in the cache; otherwise, false.</returns>
        bool TryGetCachedData(out T cachedData);
    }
}
