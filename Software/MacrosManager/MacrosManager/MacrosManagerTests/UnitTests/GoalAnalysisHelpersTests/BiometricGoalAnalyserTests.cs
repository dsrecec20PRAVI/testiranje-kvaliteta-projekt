using BusinessLayer.GoalAnalysisHelpers;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests.GoalAnalysisHelpersTests
{
    public class BiometricGoalAnalyserTests
    {
        [Fact]
        public void GetAnalysis_GivenValidBiometricGoalIsGivenInConstructor_ReturnsValidAnalysisString()
        {
            // Arrange
            var date = DateTime.Now;
            var biometricGoal = GenerateBiometricGoal(date);
            var expectedResult = GetAnalysis(date);

            var biometricGoalAnalyser = new BiometricGoalAnalyser(biometricGoal);

            // Act
            var result = biometricGoalAnalyser.GetAnalysis();

            // Assert
            Assert.Equal(expectedResult, result);
        }

        private BiometricsGoal GenerateBiometricGoal(DateTime date)
        {
            var biometric = new Biometric { name = "Weight" };
            var biometricGoal = new BiometricsGoal
            {
                endAmount = 80,
                Biometric = biometric,
                completionDate = date,
                startingnDate = date,
            };

            return biometricGoal;
        }

        private string GetAnalysis(DateTime date)
        {
            string analysis = "";

            analysis += "You are tracking your Weight\n";
            analysis += "You started this goal on " + date.ToString("dd/MM/yyyy") + "\n";
            analysis += "The end goal date is " + date.ToString("dd/MM/yyyy") + "\n";
            analysis += "Your goal amount is 80\n";

            return analysis;
        }
    }
}
