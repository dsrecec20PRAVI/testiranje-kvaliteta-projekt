using EntityLayer.Cash;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;

namespace EntityLayer.Singletons.Cache {
    /// <summary>
    /// Singleton service responsible for managing different types of caches.
    /// </summary>
    /// Author: dsrecec20
    public class CacheableService {
        private readonly Dictionary<Type, object> caches = new Dictionary<Type, object>();
        private static CacheableService instance;
        private static readonly object lockObject = new object();
        /// <summary>
        /// Private constructor to enforce singleton pattern.
        /// </summary>
        private CacheableService() {
        }
        /// <summary>
        /// Gets the singleton instance of CacheableService.
        /// </summary>
        public static CacheableService Instance {
            get {
                if (instance == null) {
                    lock (lockObject) {
                        if (instance == null) {
                            instance = new CacheableService();
                        }
                    }
                }
                return instance;
            }
        }
        /// <summary>
        /// Gets or creates a cache of the specified type.
        /// </summary>
        /// <typeparam name="T">Type of items to be cached.</typeparam>
        /// <returns>An instance of ICacheable<T>.</returns>
        public ICacheable<T> GetCache<T>() {
            Type cacheType = typeof(T);

            if (caches.ContainsKey(cacheType)) {
                return (ICacheable<T>)caches[cacheType];
            }

            var newCache = new SimpleCache<T>();
            caches[cacheType] = newCache;
            return newCache;
        }
        /// <summary>
        /// Clears all caches managed by CacheableService.
        /// </summary>
        public void ClearAllCaches() {
            foreach (var cache in caches.Values) {
                if (cache is ICacheable<T> typedCache) {
                    typedCache.ClearCache();
                }
            }
        }
    }
}
