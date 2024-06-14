using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories
{
    public interface IBiometricsGoalRepository
    {
        IEnumerable<BiometricsGoal> GetAll();
        BiometricsGoal GetById(int id);
        void Add(BiometricsGoal biometricsGoal);
        void Update(BiometricsGoal biometricsGoal);
        void Delete(int id);
        List<BiometricsGoal> GetAllByUserId(int userId);
        List<BiometricsGoal> getAllActiveByUserId(int userId);
        List<BiometricsGoal> getAllEndedByUserId(int userId);
    }
}
