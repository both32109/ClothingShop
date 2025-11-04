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
    public partial class FrmQuantityAdd : Form //form for getting quantity input for adding
    {
        public int QuantityToAdd { get { return Convert.ToInt32(txtQuantityToAdd.Text); } }// quantity public getter for use in other forms

        public FrmQuantityAdd()
        {
            InitializeComponent();
        }

        private void btnConfirm_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK; // signal confirmation
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void FrmQuantityAdd_KeyDown(object sender, KeyEventArgs e) //close form when esc is pressed
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}
