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
    /// CSV converter for converting and saving 'IntakeLog' data to a CSV file.
    /// Inherits from the base class 'CsvConverter'.
    /// </summary>
    public class IntakeLogCsvConverter : CsvConverter
    {
        /// <summary>
        /// Constructs an instance of 'IntakeLogCsvConverter' with a list of 'IntakeLog' objects.
        /// </summary>
        /// <param name="intakeLogs">List of 'IntakeLog' objects to be converted and saved.</param>
        public IntakeLogCsvConverter(List<IntakeLog> intakeLogs)
            : base()
        {
            columnNames = new[] { "Tracked item", "Amount", "Date and time" };

            rows = intakeLogs.Select(log =>
                new[] { log.TrackedItem.name, log.amount.ToString(), log.intakeTime.ToString() })
                .ToArray();

            // todo also convert intakes based on food

            this.csv = CsvWriter.WriteToText(columnNames, rows, ',');
        }
    }
}
