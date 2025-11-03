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
        public Item ItemToAddToCart { get; private set; }
        public int QuantityToAddToCart { get; private set; }

        public FormInventory(Inventory inventory)
        {
            InitializeComponent();
            _inventory = inventory;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvInventory.DataSource = null;
            dgvInventory.DataSource = _inventory.GetAllItems();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count > 0)
            {
                string selectedItemID = dgvInventory.CurrentRow.Cells["ItemID"].Value.ToString();

                using (FrmQuantityAdd addQuantityForm = new FrmQuantityAdd())
                {
                    if (addQuantityForm.ShowDialog() == DialogResult.OK)
                    {
                        int quantityToAdd = addQuantityForm.QuantityToAdd;

                        _inventory.IncreaseQuantityOfItemIfItemAlreadyExists(selectedItemID, quantityToAdd);
                    }
                }
                return;
            }
            

            using (FormAddNewProductToInventory addProductToInventoryForm = new FormAddNewProductToInventory())
            {
                if (addProductToInventoryForm.ShowDialog() == DialogResult.OK)
                {
                    Item newItemToAdd = addProductToInventoryForm.CreateItem();
                    Item existingItem = _inventory.FindItem(newItemToAdd.Brand, newItemToAdd.Type, newItemToAdd.Size, newItemToAdd.Price);

                    if (existingItem != null)
                    {
                        _inventory.IncreaseQuantityOfItemIfItemAlreadyExists(existingItem.ItemID, newItemToAdd.Quantity);
                        return;
                    }

                    _inventory.AddItem(newItemToAdd);

                    RefreshGrid();
                }
            } 
        }

        private void btnRemoveProduct_Click(object sender, EventArgs e)
        {
            if (!CheckRow())
                return;

            using (FormQuantityRemove removeProductAmount = new FormQuantityRemove())
            {
                if (removeProductAmount.ShowDialog() == DialogResult.OK)
                {
                    int productQuantityToRemove = removeProductAmount.QuantityToRemove;
                    string selectedItemID = dgvInventory.CurrentRow.Cells["ItemID"].Value.ToString();

                    _inventory.RemoveQuantityOfItem(selectedItemID, productQuantityToRemove);

                    RefreshGrid();

                }
            }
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
                MessageBox.Show("Please select a product to add/delete.");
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
                    QuantityToAddToCart = addProductForm.QuantityToAdd;

                    if (QuantityToAddToCart < 0)
                    {
                        MessageBox.Show("Please Enter Valid Amount!");
                        return;
                    }

                    // Get selected item from inventory grid
                    string selectedItemID = dgvInventory.CurrentRow.Cells["ItemID"].Value.ToString();

                    // Find item in inventory
                    ItemToAddToCart = _inventory.FindItemByID(selectedItemID);
                    if (ItemToAddToCart.Quantity < QuantityToAddToCart)
                    {
                        MessageBox.Show("Not enough stock");
                        return;
                    }
                    else
                        ItemToAddToCart.Quantity -= QuantityToAddToCart;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        private void FormInventory_KeyDown(object sender, KeyEventArgs e) //closes when press esc
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}

