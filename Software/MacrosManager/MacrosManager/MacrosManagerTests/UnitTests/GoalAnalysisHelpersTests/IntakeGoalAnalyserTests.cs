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
    public class IntakeGoalAnalyserTests
    {
        [Fact]
        public void GetAnalysis_GivenValidIntakeGoalIsGivenInConstructor_ReturnsValidAnalysisString()
        {
            //Arrange
            var date = DateTime.Now;
            var intakeGoal = GenerateIntakeGoal(date);
            var expectedResult = GetAnalysis(date);

            var intakeGoalAnalyser = new IntakeGoalAnalyser(intakeGoal);

            //Act
            var result = intakeGoalAnalyser.GetAnalysis();


            //Assert
            Assert.Equal(expectedResult, result);
        }

        private IntakeGoal GenerateIntakeGoal(DateTime date)
        {
            var measuringUnit = new MeasuringUnit { abbreviation = "g" };
            var trackedItem = new TrackedItem { name = "carbs", MeasuringUnit = measuringUnit };

            IntakeGoal intakeGoal = new IntakeGoal
            {
                amount = 150.5m,
                intakeDate = date,
                endDate = date,
                TrackedItem = trackedItem,
                User = new User()
            };

            return intakeGoal;
        }

        public string GetAnalysis(DateTime date)
        {
            string analysis = "";

            analysis += "You are tracking your carbs.\n";
            analysis += "You started this goal on " + date.ToString("dd/MM/yyyy") + ".\n";
            analysis += "The end goal date is " + date.ToString("dd/MM/yyyy") + ".\n";
            analysis += "Your goal amount is 150g.\n";

            return analysis;
        }
    }
}
