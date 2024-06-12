using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.CsvConverters
{
    public class CsvFileManager
    {
        private string lastSavePath = "";

        public void SaveFile(string fileName, string csvString)
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string fullFileName = $"{fileName}.csv";
            lastSavePath = Path.Combine(baseDirectory, fullFileName);

            File.WriteAllText(lastSavePath, csvString);
        }

        public string GetLastSavePath()
        { 
            return lastSavePath;
        }
    }
}
