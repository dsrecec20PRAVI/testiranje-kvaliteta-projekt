using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.GoalAnalysisHelpers
{
    public class BiometricGoalAnalyser
    {
        private BiometricsGoal biometricGoal; 
        public BiometricGoalAnalyser(BiometricsGoal biometricGoal)
        {
            this.biometricGoal = biometricGoal;
        }

        public string GetAnalysis() 
        {
            string analysis = "";

            analysis += "You are tracking your " + biometricGoal.Biometric.name + "\n";
            analysis += "You started this goal on " + biometricGoal.startingnDate.ToString("dd/MM/yyyy") + "\n";
            analysis += "The end goal date is " + biometricGoal.completionDate.ToString("dd/MM/yyyy") + "\n";
            analysis += "Your goal amount is " + biometricGoal.endAmount + "\n";

            //todo add more detailed analysis

            return analysis;
        }
    }
}
