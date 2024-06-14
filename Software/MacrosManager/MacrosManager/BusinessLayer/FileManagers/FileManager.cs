using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.FileManagers
{
    public class FileManager : IFileManager
    {
        public void Save(string path, string dataString)
        {
            File.WriteAllText(path, dataString);
        }
    }
}
