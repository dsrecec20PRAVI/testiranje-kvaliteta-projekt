using DataLayer;
using EntityLayer.Singletons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Calculators
{
    internal static class BmrCalculator
    {
        internal static int CalculateBmr()
        {
            /*
            User user = LoggedUserSingleton.Instance.User;

            double weight = (double)user.weight;
            double height = (double)user.height;
            double age = (double)user.age;
            bool sex = user.sex;

            double bmr = 0.0;
            
            if (sex)
            {
                bmr = (10 * weight) + (6.25 * height) - (5 * age) + 5;
            } else
            {
                bmr = (10 * weight) + (6.25 * height) - (5 * age) - 161;
            }

            return (int)bmr;*/
            return -1;
        }
    }
}
