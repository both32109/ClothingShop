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
    public partial class FormSale : Form, IValidate //form for handling sales; main form
    {
        private readonly Inventory _inventory = new Inventory(); //holds items
        private readonly SaleRecord _record; //holds sales made
        private Sale _currentSale;   // new: holds items before final sale
        private string filePathSales = "salesRecord.json";
        private string filePathInventory = "inventory.json";

        //--------------Main Methods-----------

        public FormSale(SaleRecord record)
        {
            InitializeComponent();
            _inventory.LoadFromFile(filePathInventory);
            _record = record;
            _currentSale = new Sale();
            SetupCartGrid();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCheckInventory_Click(object sender, EventArgs e) //Check inventory button
        {
            using (var invForm = new FormInventory(_inventory)) //creates temp inventory form
            {
                // Show the form and WAIT for user to finish selecting an item
                if (invForm.ShowDialog() == DialogResult.OK)
                {
                    Item item = invForm.ItemToAddToCart;
                    int quantityToAdd = invForm.QuantityToAddToCart;

                    // Create and add SaleItem to the current sale
                    SaleItem itemToAddToCart = new SaleItem(item, quantityToAdd);
                    _currentSale.AddSaleItem(itemToAddToCart);

                    RefreshCart();

                    MessageBox.Show(
                        $"{itemToAddToCart.Item.Brand.ToUpper()} - {itemToAddToCart.Item.Type.ToUpper()} ({itemToAddToCart.Item.Size.ToUpper()}) x{itemToAddToCart.QuantityInCart} added to cart!"
                    );
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e) //Adds product via data input
        {
            string brand = txtBrand.Text.Trim(); //input brand, type and size
            string type = cmbType.Text.Trim();
            string size = cmbSize.Text.Trim();

            var existingItem = _inventory.FindItem(brand, type, size); //finds item that matches data inside _inventory

            if (!CheckIfItemExists(existingItem))//Checks if item exists in _inventory
                return;

            if (!int.TryParse(numQuantity.Text, out int quantityToAdd) || quantityToAdd <= 0) //Check quantity inputted <= 0
            {
                MessageBox.Show("Enter a valid quantity!");
                return;
            }

            if (existingItem.Quantity < quantityToAdd) //Check if item stock < amount customer want to buy 
            {
                MessageBox.Show($"Not enough stock. Only {existingItem.Quantity} left.");
                return;
            }

            _currentSale.AddSaleItem(new SaleItem(existingItem, quantityToAdd)); //Add this item to the current sale (shopping cart)
            _inventory.RemoveQuantityOfItem(existingItem.ItemID, quantityToAdd);

            RefreshCart(); //Refresh shopping cart to show item 

            MessageBox.Show($"{brand.ToUpper()} - {type.ToUpper()} ({size.ToUpper()}) x{quantityToAdd} added to cart!"); //Notify user, that item has been added

            //Clear textboxes for next entry
            txtBrand.Clear();
            cmbType.Text = "";
            cmbSize.Text = "";
            numQuantity.Value = 0;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (!CheckRow())
                return;

            if (!CheckIfItemExists())
                return;

            SaleItem itemToRemove = getShoppingCartItem(); //temp field

            _currentSale.RemoveSaleItem(itemToRemove); //remove item from cart
            _inventory.IncreaseQuantityOfItemIfItemAlreadyExists(itemToRemove.Item.ItemID, itemToRemove.QuantityInCart); // Stock goes back to inventory

            MessageBox.Show("Item removed."); //notification

            RefreshCart(); //update cart
        }

        private void btnRemoveQuantity_Click(object sender, EventArgs e)
        {
            if (!CheckRow())
                return;

            if (!CheckIfItemExists())
                return;

            SaleItem itemToRemove = getShoppingCartItem();

            using (var quantityRemoveForm = new FormQuantityRemove()) //creates temp form
            {
                if (quantityRemoveForm.ShowDialog() == DialogResult.OK) //opens quantityRemoveForm
                {
                    int quantityToRemove = Math.Abs(quantityRemoveForm.QuantityToRemove); //Input from quantityRemoveForm

                    if (itemToRemove.QuantityInCart < quantityToRemove) //if user tries to remove more than amount in cart; quantityToRemove = item amount in cart
                        quantityToRemove = itemToRemove.QuantityInCart;

                    _currentSale.RemoveSaleItemMultiple(itemToRemove, quantityToRemove);
                    _inventory.IncreaseQuantityOfItemIfItemAlreadyExists(itemToRemove.Item.ItemID, quantityToRemove);

                    MessageBox.Show($"{quantityToRemove} item(s) removed.");

                    RefreshCart();
                }
            }
        }

        private void btnShowSaleRecord_Click(object sender, EventArgs e) //When clicked Show Sale Record butoon, opens Sale Record form
        {
            new FrmSaleRecord(_record).ShowDialog(); //throws sale record(_record) and open sale record form 
        }

        private void btnSell_Click(object sender, EventArgs e) //For selling items in shopping cart; generates receipt, and store transaction in _record
        {
            if (!_currentSale.ShoppingCart.Any())
            {
                MessageBox.Show("No items in cart!");
                return;
            }

            // Record sale
            _record.AddSale(_currentSale);
            _record.SaveToFile(filePathSales); //save new changes to salesRecord file
            _inventory.SaveToFile(filePathInventory); //save new changes to inventory file

            // Show receipt
            MessageBox.Show(_currentSale.GenerateReceipt(), "Receipt");

            // Start new sale
            _currentSale = new Sale();
            RefreshCart();
        }

        //-----------Support methods---------

        private void SetupCartGrid()// Configure the DataGridView, header columns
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

        private void RefreshCart() //Refreshes cart
        {
            dgvCart.Rows.Clear();
            foreach (var si in _currentSale.ShoppingCart)
            {
                dgvCart.Rows.Add(si.Item.ItemID, si.Item.Brand, si.Item.Type, si.Item.Size, si.QuantityInCart, si.Item.Price, si.Subtotal);
            }
        }

        public bool CheckRow() //method for checking if table row selection
        {
            if (dgvCart.Rows.Count == 0) //check if table is empty
            {
                MessageBox.Show("The cart is empty — there are no items to remove.");
                return false;
            }

            if (dgvCart.SelectedRows.Count == 0) //check if table row is selected
            {
                MessageBox.Show("Please select a row to remove.");
                return false;
            }
            return true;
        }

        public bool CheckIfItemExists() // check if shopping cart(_currentSale) has the item
        {
            if (getShoppingCartItem() == null) //if it doesnt exist
            {
                MessageBox.Show("Item not found in the cart.");
                return false;
            }
            return true;
        }

        public bool CheckIfItemExists(Item item) 
        {
            Item existingItem = _inventory.FindItem(item.Brand, item.Type, item.Size, item.Price);

            if (existingItem == null) //if it doesnt exist
            {
                MessageBox.Show("Item not found in the cart.");
                return false;
            }
            return true;
        }

        private SaleItem getShoppingCartItem()
        {
            string selectedItemID = dgvCart.CurrentRow.Cells["ItemID"].Value.ToString(); //grabs Item ID of current row selected
            SaleItem itemInCart = _currentSale.FindItemByID(selectedItemID);  //Find item in shopping cart(_currentSale)  via item ID

            return itemInCart;
        }

        private void FormSale_KeyDown(object sender, KeyEventArgs e) //closes form when esc pressed
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}
