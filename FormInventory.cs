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
    public partial class FormInventory : Form
    {
        private readonly Inventory _inventory;
        public Item ItemToBuy { get; private set; }
        public int QuantityToAdd { get; private set; }

        public FormInventory(Inventory inventory)
        {
            InitializeComponent();
            _inventory = inventory;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvInventory.DataSource = null;
            dgvInventory.DataSource = _inventory.GetAllItems()
                .Select(i => new
                {
                    i.ItemID,
                    i.Brand,
                    i.Type,
                    i.Size,
                    i.Price,
                    i.Quantity
                }).ToList();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {

        }

        private void btnRemoveProduct_Click(object sender, EventArgs e)
        {

        }

        public bool CheckRow()
        {
            if (dgvInventory.Rows.Count == 0)
            {
                MessageBox.Show("The Inventory is empty — there are no items to remove.");
                return false;
            }

            if (dgvInventory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to add.");
                return false;
            }
            return true;
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (!CheckRow())
                return;

            using (var addProductForm = new FormAddProductToCart())
            {
                if (addProductForm.ShowDialog() == DialogResult.OK)
                {
                    QuantityToAdd = addProductForm.QuantityToAdd;

                    // Get selected item from inventory grid
                    DataGridViewRow selectedRow = dgvInventory.SelectedRows[0];
                    string selectedItemID = Convert.ToString(selectedRow.Cells["ItemID"].Value);

                    // Find item in inventory
                    ItemToBuy = _inventory.FindItemByID(selectedItemID);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}

