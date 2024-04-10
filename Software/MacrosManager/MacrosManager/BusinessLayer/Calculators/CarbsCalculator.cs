using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Calculators
{
    internal static class CarbsCalculator
    {
        internal static int CalculateDailyCarbs(int calories)
        {
            if (calories <= 0) return 0;

            double carbs;

            carbs = ((double)calories * 0.50) / 4;

            return (int)carbs;
        }
    }
}
