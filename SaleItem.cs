using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClothingShop
{
    public class SaleItem //class for calculating subtotal of item price * quantity, and generate detail of this transaction
    {
        public Item Item { get; set; }
        public int QuantityBought { get; set; }
        public decimal Subtotal => Item.Price * QuantityBought; ///returns price * quantity

        public SaleItem(Item item, int qty)
        {
            Item = item;
            QuantityBought = qty;
        }

        public override string ToString()
        {
            return $"{Item.Brand} {Item.Type} ({Item.Size}) x{QuantityBought} = ${Subtotal:F2}";
        }
    }
}
