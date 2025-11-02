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
            inventory.AddItem(new Item("I001", "Nike", "T-Shirt", "M", 29.99m, 20));
            inventory.AddItem(new Item("I002", "Adidas", "Hoodie", "L", 59.99m, 15));
            inventory.AddItem(new Item("I003", "Puma", "Jeans", "32", 49.99m, 10));

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormSale(inventory, sales));
        }
    }
}
