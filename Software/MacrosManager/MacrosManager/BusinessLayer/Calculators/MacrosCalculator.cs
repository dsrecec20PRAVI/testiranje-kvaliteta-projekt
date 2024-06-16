using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Calculators
{
    public class MacrosCalculator
    {
        public int Weight { get; private set; }
        public int Height { get; private set; }
        public int Age { get; private set; }
        public bool Sex { get; private set; }
        public Lifestyle Lifestyle { get; private set; }

        public MacrosCalculator() : this(0, 0, 0, true, Lifestyle.Sedentary) { }

        public MacrosCalculator(int weight, int height, int age, bool sex, Lifestyle lifestyle)
        {
            Weight = weight < 0 ? 0 : weight;
            Height = height < 0 ? 0 : height;
            Age = age < 0 ? 0 : age;
            Sex = sex;
            Lifestyle = lifestyle;
        }

        public double GetCarbs()
        {
            return 0;
        }

        public double GetFat()
        {
            return 0;
        }

        public double GetFiber()
        {
            return 0;
        }

        public double GetTdee()
        {
            return 0;
        }

        public double GetWater()
        {
            return 0;
        }
    }
}
