using BusinessLayer.Calculators;
using BusinessLayer.Services;
using DataLayer;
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
        private readonly Mock<IIntakeLogService> _mockIntakeLogService;

        public CaloriesCalculatorTests() {
            _mockIntakeLogRepository = new Mock<IIntakeLogRepository>();
            _serviceIntakeLog = new IntakeLogService(_mockIntakeLogRepository.Object);

            _mockNutrientFoodAssociationRepository = new Mock<INutrientFoodAssociationRepository>();
            _serviceNutrientFoodAssociation = new NutrientFoodAssociationService(_mockNutrientFoodAssociationRepository.Object);
            _mockIntakeLogService = new Mock<IIntakeLogService>();
        }

        [Fact]
        public void GetTotalCaloriesByDate_CalculatesCalories_FromTrackedItem() {
            // Arrange
            var calculator = new CaloriesCalculator(_mockIntakeLogService.Object, _mockNutrientFoodAssociationRepository.Object);
            string date = "2024-06-15";

            var intakeLogs = new List<IntakeLog>
            {
                new IntakeLog { idTrackedItem = 1, amount = 100 },
                new IntakeLog { idTrackedItem = 2, amount = 150 }
            };

            _mockIntakeLogService.Setup(x => x.GetIntakeLogsByDate(date)).Returns(intakeLogs);

            // Act
            var result = calculator.GetTotalCaloriesByDate(date);

            // Assert
            Assert.Equal(1000, result); // 400 (Protein) + 600 (Carbs)
        }

        [Fact]
        public void GetTotalCaloriesByDate_CalculatesCalories_FromFood() {
            // Arrange
            var calculator = new CaloriesCalculator(_mockIntakeLogService.Object, _mockNutrientFoodAssociationRepository.Object);
            string date = "2024-06-15";

            var intakeLogs = new List<IntakeLog>
            {
                new IntakeLog { idFood = 1, amount = 200 }
            };

            var nutrients = new List<NutrientFoodAssociation>
            {
                new NutrientFoodAssociation { idTrackedItem = 1, idFood = 1, amount = 10 },
                new NutrientFoodAssociation { idTrackedItem = 2, idFood = 1, amount = 20 }
            };

            _mockIntakeLogService.Setup(x => x.GetIntakeLogsByDate(date)).Returns(intakeLogs);
            _mockNutrientFoodAssociationRepository.Setup(x => x.GetAll()).Returns(nutrients);

            // Act
            var result = calculator.GetTotalCaloriesByDate(date);

            // Assert
            Assert.Equal(120, result); // 40 (Protein) + 120 (Carbs)
        }
    }
}
