using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerTests.Interfaces
{
    public interface IUserFavoriteRepository
    {
        UserFavorite GetByIdUserAndIdFood(int userId, int foodId);
        List<UserFavorite> GetListById(int userId);
        void Add(UserFavorite userFavorite);
        void Update(UserFavorite userFavorite);
        void DeleteASingleFavorite(int userId, int foodId);
        void Delete(int userId);
    }
}
