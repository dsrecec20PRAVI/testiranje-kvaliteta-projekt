using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services {
    public interface IIntakeLogService : IService<IntakeLog> {
        void AddRange(List<IntakeLog> intakeLogs);
        List<IntakeLog> GetAllIntakeLogs();
        List<IntakeLog> GetAllByTrackedItem(TrackedItem trackedItem);
        List<IntakeLog> GetAllByCurrentDateAndUserIdAndTrackedItemId(DateTime date, int userId, int trackedItemId);
        List<IntakeLog> GetIntakeLogsByDate(string validDate);

    }
}
