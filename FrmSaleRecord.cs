using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClothingShop
{
    public partial class FrmSaleRecord : Form
    {
        private SaleRecord saleRecord;
        private string filePath = "sales.json";

        public FrmSaleRecord(SaleRecord saleRecordFromFormSale)
        {
            InitializeComponent();
            saleRecord = saleRecordFromFormSale;
        }

        private void FrmSaleRecord_Load(object sender, EventArgs e)
        {
            LoadSales();
            SaveSalesToFile();
        }

        private void SaveSalesToFile()
        {
            saleRecord.SaveToFile(filePath);
        }

        private void LoadSales()
        {
            saleRecord.LoadFromFile(filePath);
            dgvViewSales.DataSource = null;
            dgvViewSales.DataSource = saleRecord.GetAllSales();
            lblTotalRevenue.Text = $"Total Revenue: ${saleRecord.GetTotalRevenue():0.00}";
        }

        private void FrmSaleRecord_KeyDown(object sender, KeyEventArgs e) //when press esc, closes form
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}
