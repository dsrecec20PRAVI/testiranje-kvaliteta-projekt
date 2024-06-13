using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.GoalAnalysisHelpers
{
    /// <summary>
    /// Used for converting different logs and log lists do GoalGraphItem objects or lists. (vdraganic21)
    /// </summary>
    public static class IntakeLogConverter
    {
        /// <summary>
        /// Converts a list of IntakeLog objects into GoalGraphItem objects, considering a specified TrackedItem for nutrient calculations. (vdraganic21)
        /// </summary>
        /// <param name="intakeLogs">List of IntakeLog objects containing intake data.</param>
        /// <param name="wantedTrackItem">The specific TrackedItem for nutrient calculations.</param>
        /// <returns>List of GoalGraphItem objects representing intake logs with calculated values based on the specified TrackedItem.</returns>
        public static List<GoalGraphItem> ConvertIntakeLogs(List<IntakeLog> intakeLogs, TrackedItem wantedTrackItem)
        {
            List<GoalGraphItem> goalGraphItems = new List<GoalGraphItem>();

            intakeLogs.ForEach(il =>
            {
                if (il.IntakeType.type == "Custom log")
                {
                    GoalGraphItem goalGraphItem = new GoalGraphItem(il.amount, il.intakeTime);
                    goalGraphItems.Add(goalGraphItem);
                }
                else
                {
                    NutrientFoodAssociation nfa = il.Food.NutrientFoodAssociations.FirstOrDefault(item => item.TrackedItem == wantedTrackItem);
                    if (nfa == null) return;

                    GoalGraphItem goalGraphItem = new GoalGraphItem((decimal)((il.amount / 100) * nfa.amount), il.intakeTime);
                    goalGraphItems.Add(goalGraphItem);
                }
            });

            return goalGraphItems;
        }

        /// <summary>
        /// Converts a single IntakeLog object into a GoalGraphItem object, considering a specified TrackedItem for nutrient calculations. (vdraganic21)
        /// </summary>
        /// <param name="intakeLog">IntakeLog object containing intake data.</param>
        /// <param name="wantedTrackItem">The specific TrackedItem for nutrient calculations.</param>
        /// <returns>GoalGraphItem object representing intake log with calculated value based on the specified TrackedItem.</returns>
        public static GoalGraphItem ConvertIntakeLog(IntakeLog intakeLog, TrackedItem wantedTrackItem)
        {
            if (intakeLog.IntakeType.type == "Custom log")
            {
                return new GoalGraphItem(intakeLog.amount, intakeLog.intakeTime);
            }
            else
            {
                NutrientFoodAssociation nfa = intakeLog.Food.NutrientFoodAssociations.FirstOrDefault(item => item.TrackedItem == wantedTrackItem);
                if (nfa == null) return null;

                decimal calculatedValue = (decimal)((intakeLog.amount / 100) * nfa.amount);
                return new GoalGraphItem(calculatedValue, intakeLog.intakeTime);
            }
        }
    }
}
