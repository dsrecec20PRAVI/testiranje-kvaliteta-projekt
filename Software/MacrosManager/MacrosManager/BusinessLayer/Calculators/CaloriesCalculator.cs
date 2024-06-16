using BusinessLayer.Services;
using DataLayer;
using DataLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Calculators {
    public class CaloriesCalculator {
        private readonly INutrientFoodAssociationRepository nutrientFoodAssociationRepository;
        private readonly IIntakeLogService intakeLogService;
        private readonly INutrientFoodAssociationRepository nutrientFoodRepository;

        public CaloriesCalculator() {
            nutrientFoodAssociationRepository = new NutrientFoodAssociationRepository();
            intakeLogService = new IntakeLogService();
        }

        public CaloriesCalculator(IIntakeLogService intakeLogService, INutrientFoodAssociationRepository nutrientFoodRepository) {
            this.intakeLogService = intakeLogService;
            this.nutrientFoodRepository = nutrientFoodRepository;
        }

        public double GetTotalCaloriesByDate(string date) {
            var intakeLogs = intakeLogService.GetIntakeLogsByDate(date);
            
            double totalCalories = 0;

            foreach (var log in intakeLogs) {
                if (log.idTrackedItem.HasValue) {
                    totalCalories += CalculateCaloriesFromTrackedItem(log.idTrackedItem.Value, log.amount);
                } else if (log.idFood.HasValue) {
                    var nutrients = GetNutrientsForFood(log.idFood.Value);
                    totalCalories += CalculateCaloriesFromNutrients(nutrients, log.amount);
                }
            }

            return totalCalories;
        }

        private double CalculateCaloriesFromTrackedItem(int idTrackedItem, decimal amount) {
            switch (idTrackedItem) {
                case 1: // Protein
                    return (double)(4 * amount);
                case 2: // Carbs
                    return (double)(4 * amount);
                case 3: // Fat
                    return (double)(9 * amount);
                case 4: // Fiber
                    return (double)(2 * amount);
                case 5:
                    return 0;
                case 6:
                    return (double)amount;
            }
            return 0;
        }

        private List<NutrientFoodAssociation> GetNutrientsForFood(int idFood) {
            return nutrientFoodAssociationRepository.GetAll()
                   .Where(a => a.idFood == idFood)
                   .ToList();            
        }

        private double CalculateCaloriesFromNutrients(List<NutrientFoodAssociation> nutrients, decimal amount) {
            double totalCalories = 0;

            foreach (var nutrient in nutrients) {
                switch (nutrient.idTrackedItem) {
                    case 1:
                    case 2:
                        totalCalories += (4 * (double)nutrient.amount * (double)amount / 100);
                        break;
                    case 3:
                        totalCalories += (9 * (double)nutrient.amount * (double)amount / 100);
                        break;
                    case 4:
                        totalCalories += (2 * (double)nutrient.amount * (double)amount / 100);
                        break;
                    case 5:
                        totalCalories += 0;
                        break;
                    case 6:
                        totalCalories += (double)nutrient.amount;
                        break;
                }
            }

            return totalCalories;
        }
    }
}
