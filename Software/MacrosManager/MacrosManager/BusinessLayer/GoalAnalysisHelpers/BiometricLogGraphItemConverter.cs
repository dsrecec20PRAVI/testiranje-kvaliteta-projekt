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
    public static class BiometricsLogConverter
    {
        /// <summary>
        /// Converts a list of BiometricsLog objects into GoalGraphItem objects. (vdraganic21)
        /// </summary>
        /// <param name="biometricsLogs">List of BiometricsLog objects containing biometric data.</param>
        /// <returns>List of GoalGraphItem objects representing biometrics logs with values and dates.</returns>
        public static List<GoalGraphItem> ConvertBiometricsLogs(List<BiometricsLog> biometricsLogs)
        {
            List<GoalGraphItem> goalGraphItems = new List<GoalGraphItem>();

            biometricsLogs.ForEach(bl =>
            {
                GoalGraphItem goalGraphItem = new GoalGraphItem(bl.value, bl.date);
                goalGraphItems.Add(goalGraphItem);
            });

            return goalGraphItems;
        }

        /// <summary>
        /// Converts a single BiometricsLog object into a GoalGraphItem object. (vdraganic21)
        /// </summary>
        /// <param name="biometricsLog">BiometricsLog object containing biometric data.</param>
        /// <returns>GoalGraphItem object representing biometric log with value and date.</returns>
        public static GoalGraphItem ConvertBiometricsLog(BiometricsLog biometricsLog)
        {
            return new GoalGraphItem(biometricsLog.value, biometricsLog.date);
        }
    }
}
