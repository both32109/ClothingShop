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
    }
}

