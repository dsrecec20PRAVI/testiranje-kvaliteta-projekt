using BusinessLayer.Services;
using DataLayer.Repositories;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerUnitTests.UnitTests.Calculators {
    public class CaloriesCalculatorTests {
        private readonly Mock<IIntakeLogRepository> _mockIntakeLogRepository;
        private readonly IntakeLogService _serviceIntakeLog;

        private readonly Mock<INutrientFoodAssociationRepository> _mockNutrientFoodAssociationRepository;
        private readonly NutrientFoodAssociationService _serviceNutrientFoodAssociation;

        public CaloriesCalculatorTests() {
            _mockIntakeLogRepository = new Mock<IIntakeLogRepository>();
            _serviceIntakeLog = new IntakeLogService(_mockIntakeLogRepository.Object);

            _mockNutrientFoodAssociationRepository = new Mock<INutrientFoodAssociationRepository>();
            _serviceNutrientFoodAssociation = new NutrientFoodAssociationService(_mockNutrientFoodAssociationRepository.Object);
        }
    }
}
