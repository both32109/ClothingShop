using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ClothingShop
{
    public class Inventory : IReadWriteFile //stores items and manage them
    {
        private List<Item> _items = new List<Item>();

        public void AddItem(Item item) //add item to inventory
        {
            _items.Add(item);
        }

        public void IncreaseQuantityOfItemIfItemAlreadyExists(string id, int quantityToIncrease)
        {
            Item tempItem = FindItemByID(id);

            if (quantityToIncrease < 0)
            {
                MessageBox.Show("Please Enter Valid Amount!");
                return;
            }

            tempItem.Quantity += quantityToIncrease; //increase quantity of item by amount entered
        }

        public void RemoveQuantityOfItem(string id, int quantityToRemove) //remove quantity of item in inventory
        {
            quantityToRemove = Math.Abs(quantityToRemove); //absolute value
            Item tempItem = FindItemByID(id);

            if (tempItem.Quantity >= quantityToRemove) 
            {
                tempItem.Quantity -= quantityToRemove;
            }
            else
            {
                tempItem.Quantity = 0;
            }
        }

        public Item FindItemByID(string id) //return item that matches ID
        {
            var item = _items.FirstOrDefault(i => i.ItemID == id);
            if (item == null)
            {
                MessageBox.Show("Selected item not found in inventory.");
                return null;
            }
            return item;
        }

        public Item FindItem(string brand, string type, string size) //return item that matches brand, type, size
        {
            return _items.FirstOrDefault(i =>
                i.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase) && //ignores case sensitivity
                i.Type.Equals(type, StringComparison.OrdinalIgnoreCase) &&
                i.Size.Equals(size, StringComparison.OrdinalIgnoreCase));
        }

        public Item FindItem(string brand, string type, string size, decimal price) //overloading method, return item that matches brand, type, size, price
        {
            {
                return _items.FirstOrDefault(i =>
                    i.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase) && //ignores case sensitivity
                    i.Type.Equals(type, StringComparison.OrdinalIgnoreCase) &&
                    i.Size.Equals(size, StringComparison.OrdinalIgnoreCase) &&
                    i.Price == price);
            }
        }

        public List<Item> GetAllItems()
        {
            return _items;
        }

        public void SaveToFile(string filePath)
        {
            string jsonFormatInventory = JsonConvert.SerializeObject(_items, Formatting.Indented); //Converts list to json string
            File.WriteAllText(filePath, jsonFormatInventory); //save 
        }

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath)) //check if filepath exists
                return;

            string jsonFormatInventory = File.ReadAllText(filePath); //read data in file to string
            var tempItems = JsonConvert.DeserializeObject<List<Item>>(jsonFormatInventory); //Convert json string to list and store in temporary list
            if (tempItems != null)
            {
                _items.Clear();
                _items.AddRange(tempItems); //append temporary list(tempItems) to _items
            }
        }
    }
}
