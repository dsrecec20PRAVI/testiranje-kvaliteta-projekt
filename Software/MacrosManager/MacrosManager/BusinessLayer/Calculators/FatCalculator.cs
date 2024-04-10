using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Calculators
{
    internal static class FatCalculator
    {
        internal static int CalcualteDailyFat(int calories)
        {
            if (calories <= 0) return 0;

            double fat;

            fat = ((double)calories * 0.2) / 9;

            return (int)fat;
        }
    }
}
