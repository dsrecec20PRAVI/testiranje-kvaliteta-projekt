using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories {
    public interface IIntakeLogRepository : IRepository<IntakeLog>{
        void Add(IntakeLog entity);
        List<IntakeLog> GetAllIntakeLogs();
        IntakeLog GetById(int id);
        IEnumerable<IntakeLog> GetAll();
        void Update(IntakeLog entity);
        void Delete(int id);
        List<IntakeLog> GetAllByTrackedItem(TrackedItem trackedItem, User user);
        List<IntakeLog> GetAllByCurrentDateAndUserIdAndTrackedItemId(DateTime date, int userId, int trackedItemId);
        Task AddRangeAsync(List<IntakeLog> intakeLogs);
        void AddRange(List<IntakeLog> intakeLogs);
    }
}
