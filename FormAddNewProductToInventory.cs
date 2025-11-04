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
    public partial class FormAddNewProductToInventory : Form //form for adding new items to inventory
    {
        public string Brand { get { return txtBrand.Text.Trim(); } }
        public string Type { get { return cmbType.Text.Trim(); } }
        public string Size { get { return cmbSize.Text.Trim(); } }
        public decimal Price { get { return Convert.ToDecimal(txtPrice.Text.Trim()); } }
        public int Quantity { get { return Convert.ToInt32(numQuantity.Text.Trim()); } }

        public FormAddNewProductToInventory()
        {
            InitializeComponent();
        }

        public Item CreateItem() 
        {
            return new Item(Brand, Type, Size, Price, Quantity);
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK; // signal confirmation
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void FormAddNewProductToInventory_KeyDown(object sender, KeyEventArgs e) //closes form when esc is pressed
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}
