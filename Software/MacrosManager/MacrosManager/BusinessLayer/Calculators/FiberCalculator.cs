using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Calculators
{
    internal static class FiberCalculator
    {
        internal static int CalculateDailyFiber(int calories)
        {
            if (calories <= 0) return 0;

            double fiber;

            fiber = ((double)calories / 1000) * 14;

            return (int)fiber;
        }

    }
}
