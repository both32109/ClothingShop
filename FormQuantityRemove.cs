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
    public partial class FormQuantityRemove : Form //form for getting quantity input for removing
    {
        public int QuantityToRemove { get { return Convert.ToInt32(txtQuantityToRemove.Text); } }// public getter for use in other forms

        public FormQuantityRemove()
        {
            InitializeComponent();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK; // signal confirmation
            Close();
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void FormQuantityRemove_KeyDown(object sender, KeyEventArgs e) //closes form when esc pressed
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}
