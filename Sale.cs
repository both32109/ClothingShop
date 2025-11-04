using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClothingShop
{
    public class Sale //class for totaling price and generating receipt
    {
        public string SaleId { get; set; } //unique ID for each complete transaction
        public DateTime Date { get; set; }
        public List<SaleItem> ShoppingCart { get; private set; } //Items in shopping cart
        public decimal TotalAmount => ShoppingCart.Sum(i => i.Subtotal); //sums subtotal of all items in ItemsSold list

        public Sale()
        {
            SaleId = Guid.NewGuid().ToString().Substring(0,8).ToUpper(); //Generates unique ID 8 char length and capitalized
            Date = DateTime.Now;
            ShoppingCart = new List<SaleItem>();
        }

        public void AddSaleItem(SaleItem saleItem) //Add item customer want to buy to shopping cart
        {
            SaleItem existingItem = FindItemByID(saleItem.Item.ItemID); //check if item already exists in 

            if (existingItem != null) //if exists, increase quantity
            {
                existingItem.QuantityInCart += saleItem.QuantityInCart;
            }
            else
            {
                ShoppingCart.Add(saleItem); //else add new item to cart
            }
        }

        public void RemoveSaleItem(SaleItem saleItem) //remove item from cart
        {
            SaleItem existingItem = FindItemByID(saleItem.Item.ItemID);

            if (existingItem != null) //if item exists in cart, remove
            {
                ShoppingCart.Remove(saleItem);
                return;
            }
            MessageBox.Show("Item does not exist."); // only show if item doesnt exist
        }

        public void RemoveSaleItemMultiple(SaleItem saleItem,int qty) //remove item from cart by amount
        {
            SaleItem existingItem = FindItemByID(saleItem.Item.ItemID);

            if (existingItem != null)
            {
                existingItem.QuantityInCart -= qty; //reduce quantityInCart by quantity entered
            }

            if (existingItem.QuantityInCart <= 0) //if quantityInCart reaches 0 or negative, remove item from shopping cart
            {
                ShoppingCart.Remove(existingItem);
            }
        }

        public SaleItem FindItemByID(string itemID) //find item in shopping cart by ID
        {
            return ShoppingCart.FirstOrDefault(itemSold => itemSold.Item.ItemID == itemID);
        }

        public string GenerateReceipt() //generate receipt
        {
            var sb = new StringBuilder();
            sb.AppendLine("========= Clothing Shop =========");
            sb.AppendLine($"Sale ID: {SaleId}");
            sb.AppendLine($"Date:    {Date}");
            sb.AppendLine("---------------------------------");

            foreach (var item in ShoppingCart)
            {
                sb.AppendLine(item.ToString());
            }

            sb.AppendLine("---------------------------------");
            sb.AppendLine($"TOTAL: ${TotalAmount:F2}");
            sb.AppendLine("Thank you for shopping!");
            sb.AppendLine("=================================");
            return sb.ToString();
        }
    }
}
