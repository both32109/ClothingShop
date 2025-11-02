using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ClothingShop
{
    public class Inventory //stores items and manage them
    {
        private List<Item> _items = new List<Item>();

        public void AddItem(Item item)
        {
            _items.Add(item);
        }

        public bool RemoveItem(string id)
        {
            var item = _items.FirstOrDefault(i => i.ItemID == id);
            if (item != null)
            {
                _items.Remove(item);
                return true;
            }
            return false;
        }

        public Item FindItemByID(string id)
        {
            return _items.FirstOrDefault(i => i.ItemID == id);
        }

        public Item FindItem(string brand, string type, string size)
        {
            return _items.FirstOrDefault(i =>
                i.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase) && //ignores case sensitivity
                i.Type.Equals(type, StringComparison.OrdinalIgnoreCase) &&
                i.Size.Equals(size, StringComparison.OrdinalIgnoreCase));
        }

        public bool IncreaseStock(string id, int qty)
        {
            var item = FindItemByID(id);
            if (item != null)  //Checks if item exists
            {
                item.Quantity += qty;
                return true;
            }
            return false;
        }

        public bool ReduceStock(string id, int qty)
        {
            var item = FindItemByID(id);
            if (item != null && item.Quantity >= qty)  //Checks if item exists && item quantity >= quantity to reduce
            {
                item.Quantity -= qty;
                return true;
            } 
            return false;
        }

        public List<Item> GetAllItems()
        {
            return _items;
        }
    }
}
