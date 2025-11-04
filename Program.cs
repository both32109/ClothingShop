using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClothingShop
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Inventory inventory = new Inventory();
            SaleRecord sales = new SaleRecord();

            // Sample data
            inventory.AddItem(new Item("Nike", "T-Shirt", "M", 29.99m, 20));
            inventory.AddItem(new Item("Adidas", "Hoodie", "L", 59.99m, 15));
            inventory.AddItem(new Item("Puma", "Jeans", "XL", 49.99m, 10));

            inventory.SaveToFile("inventory.json");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormSale(sales));
        }
    }
}
