using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Indexes;
using DataLayer.Repositories;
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
        private readonly IUserFavoriteRepository repository;

        public UserFavoritesService()
        {
            repository = new UserFavoriteRepository();
        }
        public UserFavoritesService(IUserFavoriteRepository repository)
        {
            this.repository = repository;
        }
        public UserFavorite GetUserFavorite(int userId, int foodId)
        {
            var userFavorite = repository.GetByIdUserAndIdFood(userId, foodId);
            if (userFavorite == null)
            {
                throw new UserFavoriteException("User favorite does not exist");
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
            var existingFavorite = repository.GetByIdUserAndIdFood(userFavorite.idUser, userFavorite.idFood);
            if (existingFavorite != null)
            {
                throw new InvalidOperationException("This favorite already exists.");
            }
            repository.Add(userFavorite);
        }
        public void UpdateUserFavorite(UserFavorite userFavorite)
        {
            var existingFavorite = repository.GetByIdUserAndIdFood(userFavorite.idUser, userFavorite.idFood);
            if (existingFavorite == null)
            {
                throw new UserFavoriteUpdateException("User favorite does not exist");
            }
            repository.Update(userFavorite);
        }

        public void RemoveUserFavorite(UserFavorite userFavorite)
        {
            var existingFavorite = repository.GetByIdUserAndIdFood(userFavorite.idUser, userFavorite.idFood);
            if (existingFavorite == null)
            {
                throw new UserFavoriteDeleteException("User favorite does not exist");
            }
            repository.DeleteASingleFavorite(userFavorite.idUser, userFavorite.idFood);
        }

        public void RemoveAllUserFavorites(UserFavorite userFavorite)
        {
            var existingFavorite = repository.GetByIdUserAndIdFood(userFavorite.idUser, userFavorite.idFood);   
            if (existingFavorite == null)
            {
                throw new UserFavoriteDeleteException("User favorite does not exist");
            }
            repository.Delete(userFavorite.idUser);
        }

    }
}