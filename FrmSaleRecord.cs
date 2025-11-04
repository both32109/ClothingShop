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
    public partial class FrmSaleRecord : Form //form for showing total revenue and sales record; read/write from json file
    {
        private SaleRecord saleRecord;
        private string filePath = "salesRecord.json"; 

        public FrmSaleRecord(SaleRecord saleRecordFromFormSale)
        {
            InitializeComponent();
            saleRecord = saleRecordFromFormSale;
        }

        private void FrmSaleRecord_Load(object sender, EventArgs e) //when this form loads
        {
            LoadSales(); //load sales record to table
        }

        private void SaveSalesToFile() //save to file
        {
            saleRecord.SaveToFile(filePath);
        }

        private void LoadSales() //load sales record to table
        {
            saleRecord.LoadFromFile(filePath);
            dgvViewSales.DataSource = null; //empty table
            dgvViewSales.DataSource = saleRecord.GetAllSales(); //load sales record to table
            lblTotalRevenue.Text = $"Total Revenue: ${saleRecord.GetTotalRevenue():0.00}";
        }

        private void FrmSaleRecord_KeyDown(object sender, KeyEventArgs e) //when press esc, closes form
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}
