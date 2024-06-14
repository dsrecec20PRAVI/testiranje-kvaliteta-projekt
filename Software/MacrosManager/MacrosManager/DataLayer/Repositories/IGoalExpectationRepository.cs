using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories
{
    public interface IGoalExpectationRepository
    {
        GoalExpectation GetById(int id);
        void Add(GoalExpectation goalExpectation);
        IEnumerable<GoalExpectation> GetAll();
        void Update(GoalExpectation goalExpectation);
        void Delete(int id);
    }
}
