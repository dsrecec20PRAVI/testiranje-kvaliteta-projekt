using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories {
    public interface IBiometricsLogsRepository : IRepository<BiometricsLog> {
        void Add(BiometricsLog entity);
        BiometricsLog GetById(int id);
        List<BiometricsLog> GetBiometricsLogByUserId(int id);
        IEnumerable<BiometricsLog> GetAll();
        List<BiometricsLog> GetAllBiometricsLogs();
        void Update(BiometricsLog entity);
        void UpdateHeightAndWeight(BiometricsLog entity);
        void Delete(int id);
        List<BiometricsLog> GetByBiometric(Biometric biometric, User user);
    }
}
