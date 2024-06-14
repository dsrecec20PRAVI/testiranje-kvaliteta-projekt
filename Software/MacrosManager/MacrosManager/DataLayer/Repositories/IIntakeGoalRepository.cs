using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories
{
    public interface IIntakeGoalRepository
    {
        void Add(IntakeGoal entity);
        IntakeGoal GetById(int id);
        List<IntakeGoal> GetByUserId(int userId);
        IEnumerable<IntakeGoal> GetAll();
        void Update(IntakeGoal entity);
        void Delete(int id);
        List<IntakeGoal> GetAllActiveByUserId(int userId);
        List<IntakeGoal> GetAllEndedByUserId(int userId);
    }
}
