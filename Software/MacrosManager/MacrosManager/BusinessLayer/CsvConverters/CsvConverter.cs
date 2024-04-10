using Csv;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.CsvConverters
{
    /// <summary>
    /// Base class for CSV converters providing common functionality for creating and saving CSV files. (vdraganic21)
    /// </summary>
    public abstract class CsvConverter
    {
        protected string[] columnNames;
        protected string[][] rows;
        protected string csv;

        /// <summary>
        /// Saves the CSV content to a file with a given filename prefix. (vdraganic21)
        /// </summary>
        /// <param name="fileNamePrefix">The prefix to be used in the generated filename.</param>
        /// <returns>The full path of the saved file.</returns>
        public virtual string SaveFile(string fileNamePrefix)
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = $"{fileNamePrefix}{DateTime.Now.ToLongDateString()}.csv";
            string fullPath = Path.Combine(baseDirectory, fileName);

            File.WriteAllText(fullPath, csv);

            Console.WriteLine($"Current working directory: {fullPath}");

            return fullPath;
        }
    }
}
