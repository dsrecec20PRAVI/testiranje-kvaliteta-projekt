using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories {
    public interface IIntakeLogRepository : IRepository<IntakeLog>{
        List<IntakeLog> GetAllIntakeLogs();
        List<IntakeLog> GetAllByTrackedItem(TrackedItem trackedItem, User user);
        List<IntakeLog> GetAllByCurrentDateAndUserIdAndTrackedItemId(DateTime date, int userId, int trackedItemId);
        void AddRange(List<IntakeLog> intakeLogs);
        List<IntakeLog> GetIntakeLogsByDate(string date);
    }
}
