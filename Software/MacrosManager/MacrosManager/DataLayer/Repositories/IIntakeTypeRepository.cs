using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories
{
    public interface IIntakeTypeRepository
    {
        IntakeType GetById(int id);
        void Add(IntakeType intakeType);
        IEnumerable<IntakeType> GetAll();
        void Update(IntakeType intakeType);
        void Delete(int id);
    }
}
