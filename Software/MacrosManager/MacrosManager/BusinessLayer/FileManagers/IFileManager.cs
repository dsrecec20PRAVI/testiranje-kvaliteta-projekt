using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.FileManagers
{
    public interface IFileManager
    {
        void Save(string path, string dataString);
    }
}
