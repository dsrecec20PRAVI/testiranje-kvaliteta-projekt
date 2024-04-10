using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Indexes {
    /// <summary>
    /// Utility class for managing entity IDs and providing methods related to indexing.
    /// </summary>
    /// Author: dsrecec20
    public static class IndexManager {
        public static int GetNextId<TEntity>() where TEntity : class {
            using (var context = new MyAppModel()) {
                if (context.Set<TEntity>().Any()) {
                    var maxId = context.Set<TEntity>().Max(GetIdExpression<TEntity>());
                    return maxId + 1;
                } else
                {
                    return 1;
                }
            }
        }

        private static Expression<Func<TEntity, int>> GetIdExpression<TEntity>() where TEntity : class {
            var parameter = Expression.Parameter(typeof(TEntity), "e");
            var property = Expression.Property(parameter, "id");
            var lambda = Expression.Lambda<Func<TEntity, int>>(property, parameter);
            return lambda;
        }

    }
}
