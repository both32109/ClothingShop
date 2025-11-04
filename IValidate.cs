using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClothingShop
{
    public interface IValidate //interface for validating
    {
        bool CheckRow();
        bool CheckIfItemExists();
        bool CheckIfItemExists(Item item);
    }
}
