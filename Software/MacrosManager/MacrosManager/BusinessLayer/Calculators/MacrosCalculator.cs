using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Calculators
{
    public class MacrosCalculator
    {
        private int weight;
        private int height;
        private int age;

        public int Weight
        {
            get => weight;
            set => weight = value < 0 ? 0 : value;
        }

        public int Height
        {
            get => height;
            set => height = value < 0 ? 0 : value;
        }

        public int Age
        {
            get => age;
            set => age = value < 0 ? 0 : value;
        }

        public bool Sex { get; set; }
        public Lifestyle Lifestyle { get; set; }

        public MacrosCalculator() : this(0, 0, 0, true, Lifestyle.Sedentary) { }

        public MacrosCalculator(int weight, int height, int age, bool sex, Lifestyle lifestyle)
        {
            Weight = weight;
            Height = height;
            Age = age;
            Sex = sex;
            Lifestyle = lifestyle;
        }

        public double GetCarbs()
        {
            return (GetTdee() * 0.50) / 4;
        }

        public double GetFat()
        {
            return (GetTdee() * 0.2) / 9;
        }

        public double GetFiber()
        {
            return (GetTdee() / 1000) * 14;
        }

        private double GetBmr()
        {
            if (Sex == true) return ((13.7516 * weight) + (5.0033 * height) - (6.755 * age) + 66.473);
            return ((9.5634 * weight) + (1.8496 * height) - (4.6756 * age) + 655.0955);
        }

        public double GetTdee()
        {
            if (weight == 0 || height == 0 || age == 0) return 0;
            return GetBmr() * ((int)Lifestyle / 1000);
        }

        public double GetWater()
        {
            return 2.2 * weight * 0.66 * 30;
        }

        public double GetProtein()
        {
            return weight * 0.8;
        }
    }
}
