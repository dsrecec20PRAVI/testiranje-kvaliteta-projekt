using DataLayer;
using DataLayer.Indexes;
using DataLayer.Repositories;
using MacrosManagerTests.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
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
            var userFavorite = repository.GetByIdUserAndIdFood(userId, foodId);
            if (userFavorite == null)
            {
                throw new Exception("User favorite does not exist");
            }
            return repository.GetByIdUserAndIdFood(userId, foodId);
        }

        public List<UserFavorite> GetUserFavorites(int userId)
        {
            var userFavorites = repository.GetListById(userId);

            if (userFavorites.Count == 0)
            {
                return null;
            }

            return userFavorites;
        }


        public void AddUserFavorite(UserFavorite userFavorite)
        {
            var userFavoriteExists = repository.GetByIdUserAndIdFood(userFavorite.idUser, userFavorite.idFood);
            if (userFavoriteExists != null)
            {
                throw new Exception("User favorite already exists");
            }
            repository.Add(userFavorite);
        }

        public void UpdateUserFavorite(UserFavorite userFavorite)
        {
            var userFavoriteExists = repository.GetByIdUserAndIdFood(userFavorite.idUser, userFavorite.idFood);
            if (userFavoriteExists == null)
            {
                throw new Exception("User favorite does not exist");
            }
            repository.Update(userFavorite);
        }

        public void RemoveUserFavorite(UserFavorite userFavorite)
        {
            var userFavoriteExists = repository.GetByIdUserAndIdFood(userFavorite.idUser, userFavorite.idFood);
            if (userFavoriteExists == null)
            {
                throw new Exception("User favorite does not exist");
            }
            repository.DeleteASingleFavorite(userFavorite.idUser, userFavorite.idFood);
        }

        public void RemoveAllUserFavorites(UserFavorite userFavorite)
        {
            var userFavorites = repository.GetListById(userFavorite.idUser);
            if (userFavorites.Count == 0)
            {
                throw new Exception("User favorite does not exist");
            }
            repository.Delete(userFavorite.idUser);
        }

    }
}