using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories
{
    public interface IUserFavoriteRepository
    {
        UserFavorite GetByIdUserAndIdFood(int userId, int foodId);
        UserFavorite GetById(int userId);
        List<UserFavorite> GetListById(int userId);
        void Add(UserFavorite userFavorite);
        IEnumerable<UserFavorite> GetAll();
        void Update(UserFavorite userFavorite);
        void Delete(int userId);
        void DeleteASingleFavorite(int userId, int foodId);
    }
}
