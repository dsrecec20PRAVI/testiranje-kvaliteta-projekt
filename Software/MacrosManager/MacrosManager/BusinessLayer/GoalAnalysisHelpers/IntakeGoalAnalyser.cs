using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.GoalAnalysisHelpers
{
    /// <summary>
    /// Provides analysis for an IntakeGoal, including details about tracking, start and end dates, and goal amount. (vdraganic21)
    /// </summary>
    public class IntakeGoalAnalyser
    {
        private IntakeGoal intakeGoal;

        /// <summary>
        /// Initializes a new instance of the IntakeGoalAnalyser class with the specified IntakeGoal. (vdraganic21)
        /// </summary>
        /// <param name="intakeGoal">The IntakeGoal to analyze.</param>
        public IntakeGoalAnalyser(IntakeGoal intakeGoal)
        {
            this.intakeGoal = intakeGoal;
        }

        /// <summary>
        /// Generates an analysis report for the associated IntakeGoal. (vdraganic21)
        /// </summary>
        /// <returns>A string containing the analysis report.</returns>
        public string GetAnalysis()
        {
            string analysis = "";

            analysis += "You are tracking your " + intakeGoal.TrackedItem.name + ".\n";
            analysis += "You started this goal on " + intakeGoal.intakeDate.ToString() + ".\n";
            analysis += "The end goal date is " + intakeGoal.endDate.ToString() + ".\n";
            analysis += "Your goal amount is " + (int)intakeGoal.amount + intakeGoal.TrackedItem.MeasuringUnit.abbreviation + ".\n";

            //todo add more detailed analysis

            return analysis;
        }
    }
}
