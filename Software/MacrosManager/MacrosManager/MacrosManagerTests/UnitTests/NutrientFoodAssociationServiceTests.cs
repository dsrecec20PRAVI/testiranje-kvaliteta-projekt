using BusinessLayer.Services;
using DataLayer.Repositories;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerTests.UnitTests {
    public class NutrientFoodAssociationServiceTests {
        private readonly Mock<INutrientFoodAssociationRepository> _mockRepository;
        private readonly NutrientFoodAssociationService _service;

        public NutrientFoodAssociationServiceTests() {
            _mockRepository = new Mock<INutrientFoodAssociationRepository>();
            _service = new NutrientFoodAssociationService(_mockRepository.Object);
        }
    }
}
