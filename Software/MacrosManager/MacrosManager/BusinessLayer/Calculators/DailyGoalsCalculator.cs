using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Calculators
{
    public static class DailyGoalsCalculator
    {
        public static int CalculateDailyWater()
        {
            return WaterCalculator.CalculateDailyWater();
        }
        public static int CalculateDailyCalories()
        {
            return TdeeCalculator.CalculateTdee();
        }

        public static int CalculateDailyProtein()
        {
            return ProteinCalculator.CalcualteDailyProtein();
        }

        public static int CalculateDailyFiber(int calories)
        {
            return FiberCalculator.CalculateDailyFiber(calories);
        }
        public static int CalculateDailyFat(int calories)
        {
            return FatCalculator.CalcualteDailyFat(calories);
        }
        public static int CalculateDailyCarbs(int calories)
        {
            return CarbsCalculator.CalculateDailyCarbs(calories);
        }
    }
}
