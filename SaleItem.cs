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
        public int QuantityInCart { get; set; }
        public decimal Subtotal { get { return Item.Price * QuantityInCart; } }

        public SaleItem(Item item, int qty)
        {
            Item = item;
            QuantityInCart = qty;
        }

        public override string ToString() //return SaleItem detail
        {
            return $"{Item.Brand} {Item.Type} ({Item.Size}) x{QuantityInCart} = ${Subtotal:F2}";
        }
    }
}
