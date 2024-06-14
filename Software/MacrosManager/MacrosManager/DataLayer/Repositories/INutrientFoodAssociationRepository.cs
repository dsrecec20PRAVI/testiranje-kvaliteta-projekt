using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories {
    public interface INutrientFoodAssociationRepository : IRepository<NutrientFoodAssociation>  {
        void Add(NutrientFoodAssociation entity);
        void AddRange(List<NutrientFoodAssociation> entities);
        NutrientFoodAssociation GetById(int id);
        NutrientFoodAssociation GetByIdFoodAndIdTrackedItem(int idFood, int idTrackedItem);
        IEnumerable<NutrientFoodAssociation> GetAll();
        void Update(NutrientFoodAssociation entity);
        void Delete(int id);
        void DeleteASingleAssociation(int idFood, int idTrackedItem);

    }
}
