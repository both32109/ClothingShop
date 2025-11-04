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
    public partial class FormInventory : Form //form for displaying and managing inventory
    {
        private readonly Inventory _inventory = new Inventory();
        private string filePath = "inventory.json";
        public Item ItemToAddToCart { get; private set; } 
        public int QuantityToAddToCart { get; private set; }

        public FormInventory(Inventory inventory)
        {
            InitializeComponent();
            //_inventory.LoadFromFile(filePath);
            _inventory = inventory;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            
            dgvInventory.DataSource = null;
            dgvInventory.DataSource = _inventory.GetAllItems();
        }

        private void btnAddToCart_Click(object sender, EventArgs e) //Add item from inventory to shopping cart(FormSale) by selecting row
        {
            if (!CheckRow())
                return;

            using (var addQuantityForm = new FrmQuantityAdd())
            {
                if (addQuantityForm.ShowDialog() == DialogResult.OK) //opens add quantity form
                {
                    QuantityToAddToCart = addQuantityForm.QuantityToAdd;

                    if (QuantityToAddToCart < 0) //if quantity inputted is negative; end/close form
                    {
                        MessageBox.Show("Please Enter Valid Amount!");
                        return;
                    }

                    // Get selected item from inventory grid
                    string selectedItemID = dgvInventory.CurrentRow.Cells["ItemID"].Value.ToString();

                    // Find item in inventory
                    ItemToAddToCart = _inventory.FindItemByID(selectedItemID);

                    if (ItemToAddToCart.Quantity < QuantityToAddToCart) //Check if quantity to add to shopping cart is more than item stock in inventory
                    {
                        MessageBox.Show("Not enough stock");
                        return;
                    }
                    else
                        ItemToAddToCart.Quantity -= QuantityToAddToCart; //if stock >= quantity; remove stock by quantity

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e) //add item to inventory or increase item stock
        {
            if (dgvInventory.SelectedRows.Count > 0) //if table row is selected; increase stock of selected item
            {
                string selectedItemID = dgvInventory.CurrentRow.Cells["ItemID"].Value.ToString();

                using (FrmQuantityAdd addQuantityForm = new FrmQuantityAdd())
                {
                    if (addQuantityForm.ShowDialog() == DialogResult.OK)
                    {
                        int quantityToAdd = addQuantityForm.QuantityToAdd;

                        _inventory.IncreaseQuantityOfItemIfItemAlreadyExists(selectedItemID, quantityToAdd); //increase stock
                        _inventory.SaveToFile(filePath);//save new data to file

                        RefreshGrid();
                    }
                }
                return;
            }
            

            using (FormAddNewProductToInventory addProductToInventoryForm = new FormAddNewProductToInventory()) //add new item by inputting item data
            {
                if (addProductToInventoryForm.ShowDialog() == DialogResult.OK)
                {
                    Item newItemToAdd = addProductToInventoryForm.CreateItem(); //get item
                    Item existingItem = _inventory.FindItem(newItemToAdd.Brand, newItemToAdd.Type, newItemToAdd.Size, newItemToAdd.Price); //check if new item already exists or matches any item in inventory

                    if (existingItem != null) //if new item already exists; increase stock
                    {
                        _inventory.IncreaseQuantityOfItemIfItemAlreadyExists(existingItem.ItemID, newItemToAdd.Quantity);
                        _inventory.SaveToFile(filePath);
                        RefreshGrid();

                        return;
                    }

                    _inventory.AddItem(newItemToAdd); //else, add new item to inventory
                    _inventory.SaveToFile(filePath); //save new data to file

                    RefreshGrid();
                }
            } 
        }

        private void btnRemoveProduct_Click(object sender, EventArgs e) //remove items from inventory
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
                    _inventory.SaveToFile(filePath);//save new data to file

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

        private void FormInventory_KeyDown(object sender, KeyEventArgs e) //closes when press esc
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void SaveInventoryToFile() //save to file
        {
            _inventory.SaveToFile(filePath);
        }

        private void LoadInventory() //load inventory to table
        {
            _inventory.LoadFromFile(filePath);
            dgvInventory.DataSource = null; //empty table
            dgvInventory.DataSource = _inventory.GetAllItems(); //load inventory to table
        }
    }
}

