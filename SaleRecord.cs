using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Newtonsoft.Json;

namespace ClothingShop
{
    public class SaleRecord
    {
        private readonly List<Sale> _sales = new List<Sale>();

        public void AddSale(Sale sale)
        {
            _sales.Add(sale);
        }

        public List<Sale> GetAllSales()
        {
            return _sales;
        }

        public decimal GetTotalRevenue()
        {
            return _sales.Sum(s => s.TotalAmount);
        }

        public void SaveToFile(string filePath)
        {
            string json = JsonConvert.SerializeObject(_sales, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                return;

            string json = File.ReadAllText(filePath);
            var sales = JsonConvert.DeserializeObject<List<Sale>>(json);
            if (sales != null)
            {
                _sales.Clear();
                _sales.AddRange(sales);
            }
        }
    }
}
