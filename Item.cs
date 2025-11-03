using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClothingShop
{
    public class Item //represents item
    {
        public string ItemID { get; set; }
        public string Brand { get; set; }
        public string Type { get; set; }
        public string Size { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Item(string brand, string type, string size, decimal price, int quantity)
        {
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            ItemID = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            Brand = textInfo.ToTitleCase(brand.ToLower());
            Type = type;
            Size = size;
            Price = price;
            Quantity = quantity;
        }

        public override string ToString() //could use more work
        {
            return $"{Brand} {Type} ({Size}) - ${Price:F2} ({Quantity} left)";
        }
    }
}
