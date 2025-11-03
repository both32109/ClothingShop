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
    public partial class FormAddProductToCart : Form
    {
        public int QuantityToAdd { get { return Convert.ToInt32(txtQuantityToAdd.Text); } }

        public FormAddProductToCart()
        {
            InitializeComponent();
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

        private void FormAddProductToCart_KeyDown(object sender, KeyEventArgs e) //closes form when press esc
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}
