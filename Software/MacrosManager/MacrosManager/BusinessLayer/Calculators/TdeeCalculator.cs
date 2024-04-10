using DataLayer;
using EntityLayer.Singletons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Calculators
{
    internal static class TdeeCalculator
    {
        internal static int CalculateTdee()
        {
            /*
            double bmr = (double)BmrCalculator.CalculateBmr();
            user user = LoggedUserSingleton.Instance.User;

            double tdee = 0.0;

            string activityLevel = user.goal.activityLevel.level;

            switch (activityLevel)
            {
                case "SEDENTARY":
                    tdee = bmr * 1.2;
                    break;
                case "LIGHTLY_ACTIVE":
                    tdee = bmr * 1.375;
                    break;
                case "MODERATELY_ACTIVE":
                    tdee = bmr * 1.55;
                    break;
                case "VERY_ACTIVE":
                    tdee = bmr * 1.725;
                    break;
                case "EXTRA_ACTIVE":
                    tdee = bmr * 1.9;
                    break;
                default:
                    break;
            }

            return (int)tdee;*/
            return -1;
        }
        
    }
}
