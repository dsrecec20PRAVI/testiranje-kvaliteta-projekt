using BusinessLayer.CsvConverters;
using Csv;
using DataLayer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    /// <summary>
    /// CSV converter for converting and saving 'BiometricsLog' data to a CSV file. (vdraganic21)
    /// Inherits from the base class 'CsvConverter'.
    /// </summary>
    public class BiometricGoalsCsvConverter : CsvConverter
    {
        /// <summary>
        /// Constructs an instance of 'BiometricGoalsCsvConverter' with a list of 'BiometricsLog' objects. (vdraganic21)
        /// </summary>
        /// <param name="biometricsLogs">List of 'BiometricsLog' objects to be converted and saved.</param>
        public BiometricGoalsCsvConverter(List<BiometricsLog> biometricsLogs)
        {
            columnNames = new[] { "Biometric", "Value", "Date and time" };

            rows = biometricsLogs.Select(log =>
            new[] { log.Biometric.name, log.value.ToString(), log.date.ToString() })
            .ToArray();

            this.csv = CsvWriter.WriteToText(columnNames, rows, ',');
        }
    }
}
