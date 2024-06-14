using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories
{
    public interface IFoodRepository
    {
        Food GetById(int id);
        void Add(Food food);
        IEnumerable<Food> GetAll();
        void Update(Food food);
        void Delete(int id);
        List<Food> GetFoodsByFilter(string filter);
        bool Exists(string name);
    }
}
