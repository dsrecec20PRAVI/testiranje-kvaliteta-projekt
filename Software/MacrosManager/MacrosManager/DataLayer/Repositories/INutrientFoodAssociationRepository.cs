using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories {
    public interface INutrientFoodAssociationRepository : IRepository<NutrientFoodAssociation>  {
        void AddRange(List<NutrientFoodAssociation> entities);
        NutrientFoodAssociation GetByIdFoodAndIdTrackedItem(int idFood, int idTrackedItem);
        void DeleteASingleAssociation(int idFood, int idTrackedItem);

    }
}
