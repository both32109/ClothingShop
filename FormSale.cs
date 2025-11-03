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
            using (var invForm = new FormInventory(_inventory))
            {
                // Show the form and WAIT for user to finish selecting an item
                if (invForm.ShowDialog() == DialogResult.OK)
                {
                    Item itemToBuy = invForm.ItemToAddToCart;
                    int quantityToAdd = invForm.QuantityToAddToCart;

                    // Create and add SaleItem to the current sale
                    var tempSaleItem = new SaleItem(itemToBuy, quantityToAdd);
                    _currentSale.AddSaleItem(tempSaleItem);

                    RefreshCart();

                    MessageBox.Show(
                        $"{tempSaleItem.Item.Brand.ToUpper()} - {tempSaleItem.Item.Type.ToUpper()} ({tempSaleItem.Item.Size.ToUpper()}) x{tempSaleItem.QuantityBought} added to cart!"
                    );
                }
            }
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
            MessageBox.Show($"{brand.ToUpper()} - {type.ToUpper()} ({size.ToUpper()}) x{qty} added to cart!");

            // Clear textboxes for next entry
            txtBrand.Clear();
            cmbType.Text = "";
            cmbSize.Text = "";
            numQuantity.Value = 0;
        }

        public bool CheckRow()
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("The cart is empty — there are no items to remove.");
                return false;
            }

            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to remove.");
                return false;
            }
            return true;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (!CheckRow())
                return;

            DataGridViewRow selectedRow = dgvCart.SelectedRows[0];
            string selectedItemID = Convert.ToString(selectedRow.Cells["ItemID"].Value);

            SaleItem itemToRemove = _currentSale.ItemsSold.FirstOrDefault(itemSold => itemSold.Item.ItemID == selectedItemID);

            if (itemToRemove != null)
            {
                _currentSale.RemoveSaleItem(itemToRemove);
                dgvCart.Rows.Remove(selectedRow);
                _inventory.IncreaseQuantityOfItemIfItemAlreadyExists(itemToRemove.Item.ItemID, itemToRemove.QuantityBought);
                MessageBox.Show("Item removed.");
            }
            else
            {
                MessageBox.Show("Item not found in the cart.");
            }
        }

        private void btnRemoveQuantity_Click(object sender, EventArgs e)
        {
            if (!CheckRow())
                return;

            DataGridViewRow selectedRow = dgvCart.SelectedRows[0];
            string selectedItemID = Convert.ToString(selectedRow.Cells["ItemID"].Value);

            SaleItem itemToRemove = _currentSale.ItemsSold.FirstOrDefault(itemSold => itemSold.Item.ItemID == selectedItemID);

            if (itemToRemove == null)
            {
                MessageBox.Show("Item not found in the cart.");
                return;
            }

            using (var qtyForm = new FormQuantityRemove())
            {
                if (qtyForm.ShowDialog() == DialogResult.OK)
                {
                    int quantityToRemove = Math.Abs(qtyForm.QuantityToRemove);

                    if(itemToRemove.QuantityBought < quantityToRemove)
                    {
                        MessageBox.Show("Invalid Amount");
                        return;
                    }

                    _currentSale.RemoveSaleItemMultiple(itemToRemove, quantityToRemove);
                    _inventory.IncreaseQuantityOfItemIfItemAlreadyExists(itemToRemove.Item.ItemID, quantityToRemove);
                    MessageBox.Show($"{quantityToRemove} item(s) removed.");

                    RefreshCart();
                }
            }
        }

        private void btnShowSaleRecord_Click(object sender, EventArgs e)
        {
            new FrmSaleRecord(_record).ShowDialog();
        }

        private void FormSale_KeyDown(object sender, KeyEventArgs e) //closes form when esc pressed
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}
