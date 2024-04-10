using System;
using System.Collections.Generic;

namespace EntityLayer.Cash {
    /// <summary>
    /// Implementation of the SimpleCache class, which is a generic
    /// cache that implements the ICacheable interface. It allows caching items
    /// of different types, provides methods for adding items to the cache,
    /// retrieving cached items, and clearing the entire cache.
    /// </summary>
    /// Author: dsrecec20
    /// <typeparam name="T">Type of items to be cached.</typeparam>
    public class SimpleCache<T> : ICacheable<T> {
        
        private static SimpleCache<T> instance;
        private static readonly object lockObject = new object();

        /// <summary>
        /// Gets the singleton instance of SimpleCache.
        /// </summary>
        public static SimpleCache<T> Instance {
            get {
                if (instance == null) {
                    lock (lockObject) {
                        if (instance == null) {
                            instance = new SimpleCache<T>();
                        }
                    }
                }
                return instance;
            }
        }

        /// <summary>
        /// List to store cached items.
        /// </summary>
        private readonly List<T> cachedItems;

        /// <summary>
        /// Initializes a new instance of the SimpleCache class.
        /// </summary>
        public SimpleCache() {
            cachedItems = new List<T>();
        }

        /// <summary>
        /// Gets the list of cached items.
        /// </summary>
        public List<T> CachedItems => cachedItems;

        /// <summary>
        /// Adds an item to the cache.
        /// </summary>
        /// <param name="item">Item to be added to the cache.</param>
        public void AddItem(T item) {
            cachedItems.Add(item);
        }

        /// <summary>
        /// Adds an items to the cache.
        /// </summary>
        /// <param name="items">Items to be added to the cache.</param>
        public void AddItems(IEnumerable<T> items) {
            cachedItems.AddRange(items);
        }

        /// <summary>
        /// Tries to get the cached data and returns true if successful.
        /// </summary>
        /// <param name="cachedData">The cached data if available.</param>
        /// <returns>True if the data is found in the cache; otherwise, false.</returns>
        public bool TryGetCachedData(out T cachedData) {
            if (cachedItems.Count > 0) {
                cachedData = cachedItems[0];
                return true;
            }

            cachedData = default(T);
            return false;
        }

        /// <summary>
        /// Clears the entire cache.
        /// </summary>
        public void ClearCache() {
            cachedItems.Clear();
        }
    }
}
