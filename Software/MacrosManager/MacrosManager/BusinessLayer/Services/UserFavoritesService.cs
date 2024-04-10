using DataLayer;
using DataLayer.Indexes;
using DataLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class UserFavoritesService
    {
        private UserFavoriteRepository repository;

        public UserFavoritesService()
        {
            repository = new UserFavoriteRepository();
        }

        public UserFavorite GetUserFavorite(int userId, int foodId)
        {
            return repository.GetByIdUserAndIdFood(userId, foodId);
        }

        public List<UserFavorite> GetUserFavorites(int userId)
        {
            return repository.GetListById(userId);
        }


        public void AddUserFavorite(UserFavorite userFavorite)
        {
            repository.Add(userFavorite);
        }

        public void UpdateUserFavorite(UserFavorite userFavorite)
        {
            repository.Update(userFavorite);
        }

        public void RemoveUserFavorite(UserFavorite userFavorite)
        {
            repository.DeleteASingleFavorite(userFavorite.idUser, userFavorite.idFood);
        }

        public void RemoveAllUserFavorites(UserFavorite userFavorite)
        {
            repository.Delete(userFavorite.idUser);
        }

    }
}