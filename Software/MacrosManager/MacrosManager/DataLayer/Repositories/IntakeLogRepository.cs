using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Exceptions;
using DataLayer.Indexes;

namespace DataLayer.Repositories {
    /// <summary>
    /// Repository class for managing operations related to intake log entities in the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeLogRepository : IIntakeLogRepository {
        /// <summary>
        /// Adds a new intake log entity to the database.
        /// </summary>
        /// <param name="entity">The intake log entity to be added.</param>
        /// <author>dsrecec20</author>
        public void Add(IntakeLog entity) {
            entity.id = IndexManager.GetNextId<IntakeLog>();
            try {
                using (var context = new MyAppModel()) {
                    context.IntakeLogs.Add(entity);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new IntakeLogInsertException("Failed to add intake log.", ex);
            }
        }

        /// <summary>
        /// Retrieves all intake log entities from the database, including related TrackedItem, Food, and IntakeType entities.
        /// </summary>
        /// <returns>A list of intake log entities with related TrackedItem, Food, and IntakeType entities.</returns>
        public List<IntakeLog> GetAllIntakeLogs() {
            try {
                using (var context = new MyAppModel()) {
                    return context.IntakeLogs
                        .Include(i => i.TrackedItem)
                        .Include(i => i.Food)
                        .Include(i => i.IntakeType)
                        .ToList();
                }
            } catch (Exception ex) {
                throw new IntakeLogException("Failed to retrieve all intake logs.", ex);
            }
        }

        /// <summary>
        /// Retrieves intake log entities for a specific date from the database, including related TrackedItem, Food, and IntakeType entities.
        /// </summary>
        /// <param name="date">The date in "yyyy-MM-dd" format for which intake logs are to be retrieved.</param>
        /// <returns>A list of intake log entities for the specified date with related TrackedItem, Food, and IntakeType entities.</returns>
        /// <exception cref="IntakeLogException">Thrown when there is an error in retrieving the intake logs.</exception>
        public List<IntakeLog> GetIntakeLogsByDate(string date) {
            try {
                if (!DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate)) {
                    throw new ArgumentException("The date parameter is not in the correct format. Expected format: yyyy-MM-dd.");
                }

                using (var context = new MyAppModel()) {
                    return context.IntakeLogs
                        .Include(i => i.TrackedItem)
                        .Include(i => i.Food)
                        .Include(i => i.IntakeType)
                        .Include(i => i.User)
                        .Where(i => i.intakeTime.Date == parsedDate.Date)
                        .ToList();
                }
            } catch (Exception ex) {
                throw new IntakeLogException("Failed to retrieve intake logs for the specified date.", ex);
            }
        }

        /// <summary>
        /// Retrieves an intake log entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the intake log entity to retrieve.</param>
        /// <returns>The intake log entity with the specified ID.</returns>
        /// <author>dsrecec20</author>
        public IntakeLog GetById(int id) {
            try {
                using (var context = new MyAppModel()) {
                    return context.IntakeLogs.Find(id);
                }
            } catch (Exception ex) {
                throw new IntakeLogException("Failed to retrieve intake log by ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves all intake log entities from the database.
        /// </summary>
        /// <returns>A collection of all intake log entities.</returns>
        /// <author>dsrecec20</author>
        public IEnumerable<IntakeLog> GetAll() {
            try {
                using (var context = new MyAppModel()) {
                    return context.IntakeLogs.ToList();
                }
            } catch (Exception ex) {
                throw new IntakeLogException("Failed to retrieve all intake logs.", ex);
            }
        }

        /// <summary>
        /// Updates an existing intake log entity in the database.
        /// </summary>
        /// <param name="entity">The intake log entity to be updated.</param>
        /// <author>dsrecec20</author>
        public void Update(IntakeLog entity) {
            try {
                using (var context = new MyAppModel()) {
                    var existingEntity = context.IntakeLogs.Find(entity.id);

                    if (existingEntity != null) {
                        existingEntity.amount = entity.amount;
                        existingEntity.intakeTime = entity.intakeTime;
                        existingEntity.idFood = entity.idFood;
                        existingEntity.idTrackedItem = entity.idTrackedItem;
                        existingEntity.idUser = entity.idUser;
                        existingEntity.idIntakeType = entity.idIntakeType;

                        context.SaveChanges();
                    }else {
                        throw new IntakeLogUpdateException("Failed to update intake log.");
                    }
                }
            } catch (Exception ex) {
                throw new IntakeLogUpdateException("Failed to update intake log.", ex);
            }
        }

        /// <summary>
        /// Deletes an intake log entity by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the intake log entity to delete.</param>
        /// <author>dsrecec20</author>
        public void Delete(int id) {
            try {
                using (var context = new MyAppModel()) {
                    var entityToDelete = context.IntakeLogs.Find(id);

                    if (entityToDelete != null) {
                        context.IntakeLogs.Remove(entityToDelete);
                        context.SaveChanges();
                    }else {
                    throw new IntakeLogDeleteException("Failed to delete intake log.");
                }
            }
            } catch (Exception ex) {
                throw new IntakeLogDeleteException("Failed to delete intake log.", ex);
            }
        }

        /// <summary>
        /// Retrieves all user's intake log entities associated with a specific TrackedItem from the database.
        /// </summary>
        /// <param name="trackedItem">The TrackedItem entity.</param>
        /// <param name="user">The User entity.</param>
        /// <returns>A list of intake log entities associated with the specified TrackedItem and User.</returns>
        public List<IntakeLog> GetAllByTrackedItem(TrackedItem trackedItem, User user) {
            try {
                using (var context = new MyAppModel()) {
                    var query = from il in context.IntakeLogs
                                where il.TrackedItem.id == trackedItem.id || il.Food.NutrientFoodAssociations.Any(nfa => nfa.idTrackedItem == trackedItem.id)
                                select il;
                    query = query.Include(il => il.TrackedItem);

                    return query.ToList();
                }
            } catch (Exception ex) {
                throw new IntakeLogException("Failed to retrieve all user's intake logs by tracked item.", ex);
            }
        }
        /// Author: mcrnolatec
        public List<IntakeLog> GetAllByCurrentDateAndUserIdAndTrackedItemId(DateTime date, int userId, int trackedItemId)
        {
            try
            {
                using (var context = new MyAppModel())
                {
                    var query = from ig in context.IntakeLogs
                                where ig.idUser == userId && trackedItemId == ig.idTrackedItem && date.Day == ig.intakeTime.Day
                                select ig;

                    return query.ToList();
                }
            } catch (Exception ex)
            {
                throw new IntakeLogException("Failed to all user's intake logs by tracked item.", ex);
            }
        }

        public void AddRange(List<IntakeLog> intakeLogs) {
            try {
                var nextId = IndexManager.GetNextId<IntakeLog>();
                foreach (var intakeLog in intakeLogs) {
                    intakeLog.id = nextId++;
                }

                using (var context = new MyAppModel()) {
                    context.IntakeLogs.AddRange(intakeLogs);
                    context.SaveChanges();
                }
            } catch (Exception ex) {
                throw new IntakeLogInsertException("Failed to add range of intake logs.", ex);
            }
        }
    }
}
