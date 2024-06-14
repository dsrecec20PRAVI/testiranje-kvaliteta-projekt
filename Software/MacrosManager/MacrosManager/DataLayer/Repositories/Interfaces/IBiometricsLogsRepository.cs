using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories {
    public interface IBiometricsLogsRepository : IRepository<BiometricsLog> {
        List<BiometricsLog> GetBiometricsLogByUserId(int id);
        List<BiometricsLog> GetAllBiometricsLogs();
        void UpdateHeightAndWeight(BiometricsLog entity);
        List<BiometricsLog> GetByBiometric(Biometric biometric, User user);
    }
}
