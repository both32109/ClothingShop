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
    public partial class FormSale : Form
    {
        private readonly Inventory _inventory;
        private readonly SaleRecord _record;
        private Sale _currentSale;   // new: holds items before final sale

        public FormSale(Inventory inventory, SaleRecord record)
        {
            InitializeComponent();
            _inventory = inventory;
            _record = record;
            _currentSale = new Sale();
            SetupCartGrid();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void SetupCartGrid()// Configure the DataGridView
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Add("ItemID", "ItemID");
            dgvCart.Columns.Add("Brand", "Brand");
            dgvCart.Columns.Add("Type", "Type");
            dgvCart.Columns.Add("Size", "Size");
            dgvCart.Columns.Add("Quantity", "Quantity");
            dgvCart.Columns.Add("UnitPrice", "Unit Price");
            dgvCart.Columns.Add("Subtotal", "Subtotal");
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            foreach (var si in _currentSale.ItemsSold)
            {
                dgvCart.Rows.Add(si.Item.ItemID, si.Item.Brand, si.Item.Type, si.Item.Size, si.QuantityBought, si.Item.Price, si.Subtotal);
            }
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            if (!_currentSale.ItemsSold.Any())
            {
                MessageBox.Show("No items in cart!");
                return;
            }

            // Deduct stock for all sold items
            foreach (var si in _currentSale.ItemsSold)
            {
                var item = _inventory.FindItemByID(si.Item.ItemID);
                if (item != null)
                {
                    _inventory.ReduceStock(item.ItemID, si.QuantityBought);
                }
            }

            // Record sale
            _record.AddSale(_currentSale);

            // Show receipt
            MessageBox.Show(_currentSale.GenerateReceipt(), "Receipt");

            // Start new sale
            _currentSale = new Sale();
            RefreshCart();
        }

        private void btnCheckInventory_Click(object sender, EventArgs e)
        {
            new FormInventory(_inventory).ShowDialog();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string brand = txtBrand.Text.Trim();
            string type = cmbType.Text.Trim();
            string size = cmbSize.Text.Trim();

            var item = _inventory.FindItem(brand, type, size);
            if (item == null)
            {
                MessageBox.Show("Item not found!");
                return;
            }

            if (!int.TryParse(numQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Enter a valid quantity!");
                return;
            }

            if (item.Quantity < qty)
            {
                MessageBox.Show($"Not enough stock. Only {item.Quantity} left.");
                return;
            }

            // Add this product line to the current sale (like a cart)
            var saleItem = new SaleItem(item, qty);
            _currentSale.AddSaleItem(saleItem);

            RefreshCart();
            MessageBox.Show($"{brand} {type} added to cart!");

            // Clear textboxes for next entry
            txtBrand.Clear();
            cmbType.Text = "";
            cmbSize.Text = "";
            numQuantity.Value = 0;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("The cart is empty — there are no items to remove.");
                return;
            }

            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to remove.");
                return;
            }

            DataGridViewRow selectedRow = dgvCart.SelectedRows[0];
            string selectedItemID = Convert.ToString(selectedRow.Cells["ItemID"].Value);

            SaleItem itemToRemove = _currentSale.ItemsSold.FirstOrDefault(itemSold => itemSold.Item.ItemID == selectedItemID);

            if (itemToRemove != null)
            {
                _currentSale.RemoveSaleItem(itemToRemove);
                dgvCart.Rows.Remove(selectedRow);
                MessageBox.Show("Item removed.");
            }
            else
            {
                MessageBox.Show("Item not found in the cart.");
            }
        }
    }
}
