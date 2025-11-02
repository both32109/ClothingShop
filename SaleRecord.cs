using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClothingShop
{
    public class SaleRecord
    {
        private readonly List<Sale> _sales = new List<Sale>(); //stores all sale made(receipt)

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
    }
}
