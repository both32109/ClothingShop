using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClothingShop
{
    public class Sale //class for totaling price and generating receipt
    {
        public string SaleId { get; set; }
        public DateTime Date { get; set; }
        public List<SaleItem> ItemsSold { get; private set; }
        public decimal TotalAmount => ItemsSold.Sum(i => i.Subtotal); //sums subtotal of all items in ItemsSold list

        public Sale()
        {
            SaleId = Guid.NewGuid().ToString().Substring(0,8).ToUpper(); //Generates unique ID 8 char length and capitalized
            Date = DateTime.Now;
            ItemsSold = new List<SaleItem>();
        }

        public void AddSaleItem(SaleItem saleItem)
        {
            var existingItem = ItemsSold.FirstOrDefault(i => i.Item.ItemID == saleItem.Item.ItemID);

            if (existingItem != null)
            {
                existingItem.QuantityBought += saleItem.QuantityBought;
            }
            else
            {
                ItemsSold.Add(saleItem);
            }
        }

        public void RemoveSaleItem(SaleItem saleItem)
        {
            var existingItem = ItemsSold.FirstOrDefault(i => i.Item.ItemID == saleItem.Item.ItemID);

            if (existingItem != null)
            {
                existingItem.QuantityBought -= saleItem.QuantityBought;
            }

            if (existingItem.QuantityBought <= saleItem.QuantityBought)
            {
                ItemsSold.Remove(saleItem);
            }
        }

        public void RemoveSaleItemMultiple(SaleItem saleItem,int qty)
        {
            var existingItem = ItemsSold.FirstOrDefault(i => i.Item.ItemID == saleItem.Item.ItemID);

            if (existingItem != null)
            {
                existingItem.QuantityBought -= qty;
            }

            if (existingItem.QuantityBought <= qty)
            {
                ItemsSold.Remove(saleItem);
            }
        }

        public string GenerateReceipt()
        {
            var sb = new StringBuilder();
            sb.AppendLine("========= Clothing Shop =========");
            sb.AppendLine($"Sale ID: {SaleId}");
            sb.AppendLine($"Date:    {Date}");
            sb.AppendLine("---------------------------------");

            foreach (var item in ItemsSold)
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
