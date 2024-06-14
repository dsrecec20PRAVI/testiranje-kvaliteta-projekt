using BusinessLayer.Services;
using DataLayer.Repositories;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerTests.UnitTests
{
    public class UserFavoritesServiceTests
    {
        private readonly Mock<IUserFavoriteRepository> _mockRepository;
        private readonly UserFavoritesService _userFavoritesService;
        public UserFavoritesServiceTests()
        {
            _mockRepository = new Mock<IUserFavoriteRepository>();
            _userFavoritesService = new UserFavoritesService(_mockRepository.Object);
        }

    }
}
