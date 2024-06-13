using BusinessLayer.FileManagers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.CsvConverters
{
    /// <summary>
    /// Provides functionality to work with CSV files. (vdraganic21)
    /// </summary>
    public class CsvFileManager
    {
        private string lastSavePath = "";
        private readonly IFileManager fileManager;

        public CsvFileManager(IFileManager fileManager)
        {
            this.fileManager = fileManager;
        }

        /// <summary>
        /// Saves the provided CSV string to a file with the specified fileName in the application's base directory. (vdraganic21)
        /// </summary>
        /// <param name="fileName">Name of the CSV file to save (without extension).</param>
        /// <param name="csvString">CSV data to save as a string.</param>
        public void SaveFile(string fileName, string csvString)
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string fullFileName = $"{fileName}.csv";
            lastSavePath = Path.Combine(baseDirectory, fullFileName);

            fileManager.Save(lastSavePath, csvString);
        }

        /// <summary>
        /// Retrieves the last saved file path of the CSV file. (vdraganic21)
        /// </summary>
        /// <returns>Last saved file path as a string.</returns>
        public string GetLastSavePath()
        {
            return lastSavePath;
        }
    }
}