using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SystemManagementStoreX.BLL;
using SystemManagementStoreX.DAL;

namespace SystemManagementStoreX.GUI
{
    public partial class frmCreateSaleOrder : Form
    {
        private ProductDAL productDal = new ProductDAL();
        private SaleDAL saleDal = new SaleDAL();
        private CustomerDAL customerDal = new CustomerDAL();

        public frmCreateSaleOrder() { InitializeComponent(); }

        private void frmCreateSaleOrder_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            ClearForm();
        }

        private void LoadComboBoxes()
        {
            try
            {
                cboCustomers.DataSource = customerDal.GetCustomersForComboBox();
                cboCustomers.DisplayMember = "DisplayName";
                cboCustomers.ValueMember = "CustomerID";

                cboProducts.DataSource = productDal.GetProductsForComboBox();
                cboProducts.DisplayMember = "DisplayName";
                cboProducts.ValueMember = "ProductID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (cboProducts.SelectedValue == null)
            {
                MessageBox.Show("Please select a product.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = (int)cboProducts.SelectedValue;
            int quantity = (int)numQuantity.Value;

            try
            {
                DataRow productDetails = productDal.GetProductDetails(productId);

                if (productDetails != null)
                {
                    decimal unitPrice = (decimal)productDetails["SellingPrice"];
                    int inventoryQty = (int)productDetails["InventoryQuantity"];

                    if (quantity > inventoryQty)
                    {
                        MessageBox.Show($"Not enough stock for this product. Available: {inventoryQty}", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    foreach (DataGridViewRow row in dgvOrderDetails.Rows)
                    {
                        if ((int)row.Cells["colProductID"].Value == productId)
                        {
                            int newQty = (int)row.Cells["colQuantity"].Value + quantity;
                            if (newQty > inventoryQty)
                            {
                                MessageBox.Show($"Cannot add more. Total quantity would exceed stock. Available: {inventoryQty}", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            row.Cells["colQuantity"].Value = newQty;
                            row.Cells["colLineTotal"].Value = newQty * unitPrice;
                            UpdateTotalAmount();
                            return;
                        }
                    }

                    dgvOrderDetails.Rows.Add(productId, cboProducts.Text, quantity, unitPrice, quantity * unitPrice);
                    UpdateTotalAmount();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding to cart: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvOrderDetails.SelectedRows.Count > 0)
            {
                dgvOrderDetails.Rows.RemoveAt(dgvOrderDetails.SelectedRows[0].Index);
                UpdateTotalAmount();
            }
            else
            {
                MessageBox.Show("Please select an item to remove.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateTotalAmount()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvOrderDetails.Rows)
            {
                total += Convert.ToDecimal(row.Cells["colLineTotal"].Value);
            }
            lblTotalAmount.Text = total.ToString("N2");
        }

        private void btnFinalizeSale_Click(object sender, EventArgs e)
        {
            if (cboCustomers.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvOrderDetails.Rows.Count == 0)
            {
                MessageBox.Show("The cart is empty.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int customerId = (int)cboCustomers.SelectedValue;
                int employeeId = CurrentUser.EmployeeID;

                DataTable productList = new DataTable();
                productList.Columns.Add("ProductID", typeof(int));
                productList.Columns.Add("Quantity", typeof(int));

                foreach (DataGridViewRow row in dgvOrderDetails.Rows)
                {
                    productList.Rows.Add(
                        Convert.ToInt32(row.Cells["colProductID"].Value),
                        Convert.ToInt32(row.Cells["colQuantity"].Value)
                    );
                }

                bool success = saleDal.CreateSale(customerId, employeeId, productList);

                if (success)
                {
                    MessageBox.Show("Sale created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadComboBoxes(); // Tải lại để cập nhật tồn kho
                }
                else
                {
                    MessageBox.Show("Failed to create sale. Please check stock levels.", "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException sqlex)
            {
                MessageBox.Show(sqlex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            cboCustomers.SelectedIndex = -1;
            cboProducts.SelectedIndex = -1;
            numQuantity.Value = 1;
            dgvOrderDetails.Rows.Clear();
            lblTotalAmount.Text = "0.00";
        }
    }
}
