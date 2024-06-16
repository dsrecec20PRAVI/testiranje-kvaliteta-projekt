using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Calculators
{
    /// <summary>
    /// The MacrosCalculator class provides methods to calculate various macronutrient
    /// and daily energy expenditure values based on the user's weight, height, age, sex, 
    /// and lifestyle. (vdraganic21)
    /// </summary>
    public class MacrosCalculator
    {
        private double weight;
        private double height;
        private double age;

        public double Weight
        {
            get => weight;
            set => weight = value < 0 ? 0 : value;
        }

        public double Height
        {
            get => height;
            set => height = value < 0 ? 0 : value;
        }

        public double Age
        {
            get => age;
            set => age = value < 0 ? 0 : value;
        }

        public bool Sex { get; set; }
        public Lifestyle Lifestyle { get; set; }

        public MacrosCalculator() : this(0, 0, 0, true, Lifestyle.Sedentary) { }

        public MacrosCalculator(double weight, double height, double age, bool sex, Lifestyle lifestyle)
        {
            Weight = weight;
            Height = height;
            Age = age;
            Sex = sex;
            Lifestyle = lifestyle;
        }

        /// <summary>
        /// Calculates the daily carbohydrate intake in grams based on the user's total daily energy expenditure (TDEE). (vdraganic21)
        /// </summary>
        /// <returns>The daily carbohydrate intake in grams.</returns>
        public double GetCarbs()
        {
            return (GetTdee() * 0.50) / 4;
        }

        /// <summary>
        /// Calculates the daily fat intake in grams based on the user's total daily energy expenditure (TDEE). (vdraganic21)
        /// </summary>
        /// <returns>The daily fat intake in grams.</returns>
        public double GetFat()
        {
            return (GetTdee() * 0.2) / 9;
        }

        /// <summary>
        /// Calculates the daily fiber intake in grams based on the user's total daily energy expenditure (TDEE). (vdraganic21)
        /// </summary>
        /// <returns>The daily fiber intake in grams.</returns>
        public double GetFiber()
        {
            return (GetTdee() / 1000) * 14;
        }

        /// <summary>
        /// Calculates the basal metabolic rate (BMR) based on the user's weight, height, age, and sex. (vdraganic21)
        /// </summary>
        /// <returns>The basal metabolic rate (BMR).</returns>
        private double GetBmr()
        {
            if (Sex == true) return ((13.7516 * weight) + (5.0033 * height) - (6.755 * age) + 66.473);
            return ((9.5634 * weight) + (1.8496 * height) - (4.6756 * age) + 655.0955);
        }

        /// <summary>
        /// Calculates the total daily energy expenditure (TDEE) based on the user's basal metabolic rate (BMR) and lifestyle. (vdraganic21)
        /// </summary>
        /// <returns>The total daily energy expenditure (TDEE).</returns>
        public double GetTdee()
        {
            if (weight == 0 || height == 0 || age == 0) return 0;
            var bmr = GetBmr();
            var factor = ((double)((int)Lifestyle) / 1000);
            return bmr * factor;
        }

        /// <summary>
        /// Calculates the daily water intake in milliliters based on the user's weight. (vdraganic21)
        /// </summary>
        /// <returns>The daily water intake in milliliters.</returns>
        public double GetWater()
        {
            return 2.2 * weight * 0.66 * 30;
        }

        /// <summary>
        /// Calculates the daily protein intake in grams based on the user's weight. (vdraganic21)
        /// </summary>
        /// <returns>The daily protein intake in grams.</returns>
        public double GetProtein()
        {
            return weight * 0.8;
        }
    }
}
