using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Newtonsoft.Json;
using System.Security.Policy;

namespace ClothingShop
{
    public class SaleRecord : IReadWriteFile //class for managing sale record
    {
        private readonly List<Sale> _sales = new List<Sale>(); //list of completed sales/transactions made

        public void AddSale(Sale sale) //add completed sale to record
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
            string jsonFormatSalesRecord = JsonConvert.SerializeObject(_sales, Formatting.Indented); //Converts list to json string
            File.WriteAllText(filePath, jsonFormatSalesRecord); //save 
        }

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath)) //check if filepath exists
                return;

            string jsonFormatSalesRecord = File.ReadAllText(filePath); //read data in file to string
            var tempSales = JsonConvert.DeserializeObject<List<Sale>>(jsonFormatSalesRecord); //Convert json string to list and store in temporary list
            if (tempSales != null) 
            {
                _sales.Clear();
                _sales.AddRange(tempSales); //append temporary list(tempSales) to _sales 
            }
        }
    }
}
