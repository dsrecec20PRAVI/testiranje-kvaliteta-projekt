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
        private UserFavoriteRepository repository;
        private readonly IUserFavoriteRepository _repository;

        public UserFavoritesService()
        {
            repository = new UserFavoriteRepository();
        }
        public UserFavoritesService(IUserFavoriteRepository repository)
        {
            this._repository = repository;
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
            ValidateUserFavorite(userFavorite);
            repository.Add(userFavorite);
        }

        private void ValidateUserFavorite(UserFavorite userFavorite)
        {
            var existingFavorite = repository.GetByIdUserAndIdFood(userFavorite.idUser, userFavorite.idFood);
            foreach (var favorite in repository.GetListById(userFavorite.idUser))
            {
                if (favorite.idFood == userFavorite.idFood)
                {
                    throw new InvalidOperationException("This favorite already exists.");
                }
            }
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