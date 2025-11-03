using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ClothingShop
{
    public class Inventory //stores items and manage them
    {
        private List<Item> _items = new List<Item>();

        public void AddItem(Item item)
        {
            _items.Add(item);
        }

        public void IncreaseQuantityOfItemIfItemAlreadyExists(string id, int quantityToIncrease)
        {
            var tempItem = _items.FirstOrDefault(i => i.ItemID == id);

            if (quantityToIncrease < 0)
            {
                MessageBox.Show("Please Enter Valid Amount!");
                return;
            }

            if (tempItem != null)
            {
                tempItem.Quantity += quantityToIncrease;
            }
        }

        public void RemoveItem(string id) //no use
        {
            var tempItem = _items.FirstOrDefault(i => i.ItemID == id);

            if (tempItem != null)
            {
                _items.Remove(tempItem);
            }
        }

        public void RemoveQuantityOfItem(string id, int quantityToRemove)
        {
            quantityToRemove = Math.Abs(quantityToRemove);
            var tempItem = _items.FirstOrDefault(i => i.ItemID == id);

            if (tempItem == null)
            {
                MessageBox.Show("Item not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tempItem.Quantity >= quantityToRemove)
            {
                tempItem.Quantity -= quantityToRemove;
            }
            else
            {
                tempItem.Quantity = 0;
            }
        }

        public Item FindItemByID(string id)
        {
            var item = _items.FirstOrDefault(i => i.ItemID == id);
            if (item == null)
            {
                MessageBox.Show("Selected item not found in inventory.");
                return null;
            }
            return item;
        }

        public Item FindItem(string brand, string type, string size)
        {
            return _items.FirstOrDefault(i =>
                i.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase) && //ignores case sensitivity
                i.Type.Equals(type, StringComparison.OrdinalIgnoreCase) &&
                i.Size.Equals(size, StringComparison.OrdinalIgnoreCase));
        }

        public Item FindItem(string brand, string type, string size, decimal price)
        {
            return _items.FirstOrDefault(i =>
                i.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase) && //ignores case sensitivity
                i.Type.Equals(type, StringComparison.OrdinalIgnoreCase) &&
                i.Size.Equals(size, StringComparison.OrdinalIgnoreCase) &&
                i.Price == price);
        }

        public List<Item> GetAllItems()
        {
            return _items;
        }
    }
}
