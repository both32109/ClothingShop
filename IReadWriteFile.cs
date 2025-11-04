using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClothingShop
{
    public interface IReadWriteFile
    {
        void SaveToFile(string filePath);
        void LoadFromFile(string filePath);
    }
}
