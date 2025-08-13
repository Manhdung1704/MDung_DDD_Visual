using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SystemManagementStoreX.BLL;
using SystemManagementStoreX.DAL;

namespace SystemManagementStoreX.GUI
{
    public partial class frmProductManagement : Form
    {
        private ProductDAL productDal = new ProductDAL();
        private int selectedProductId = -1;
        private DataTable allProductsTable;

        public frmProductManagement()
        {
            InitializeComponent();
        }

        private void frmProductManagement_Load(object sender, EventArgs e)
        {
            LoadProductsGrid();
            SetPermissions();
        }
        private void SetPermissions()
        {
            // Lấy vai trò của người dùng hiện tại, chuyển sang chữ thường để dễ so sánh
            string userRole = CurrentUser.Role.ToLower();

            // Mặc định, chỉ cho phép xem và tìm kiếm
            // Vô hiệu hóa các nút chức năng thêm, sửa, xóa
            btnAdd.Enabled = false;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            // Chỉ kích hoạt các nút này nếu người dùng là 'admin'
            if (userRole == "admin")
            {
                btnAdd.Enabled = true;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
            // Nếu bạn muốn Sales cũng có một số quyền, bạn có thể thêm điều kiện ở đây
            // Ví dụ: cho phép Sales cập nhật
            /*
            else if (userRole == "sales")
            {
                btnUpdate.Enabled = true;
            }
            */
        }

        private void LoadProductsGrid()
        {
            try
            {
                dgvProducts.SelectionChanged -= dgvProducts_SelectionChanged;

                allProductsTable = productDal.GetProducts();
                dgvProducts.DataSource = allProductsTable;

                if (dgvProducts.Columns["ProductID"] != null)
                {
                    dgvProducts.Columns["ProductID"].Visible = false;
                }
                if (dgvProducts.Columns["CostPrice"] != null)
                {
                    dgvProducts.Columns["CostPrice"].DefaultCellStyle.Format = "N2";
                }
                if (dgvProducts.Columns["SellingPrice"] != null)
                {
                    dgvProducts.Columns["SellingPrice"].DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
                ClearForm();
            }
        }

        private void ClearForm()
        {
            txtProductCode.Clear();
            txtProductName.Clear();
            numSellingPrice.Value = 0;
            numInventory.Value = 0;
            chkIsActive.Checked = true;
            selectedProductId = -1;
            dgvProducts.ClearSelection();
            txtProductCode.Focus();
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvProducts.SelectedRows[0];

                selectedProductId = DataConverter.ToInt(row.Cells["ProductID"].Value);
                txtProductCode.Text = DataConverter.ToString(row.Cells["ProductCode"].Value);
                txtProductName.Text = DataConverter.ToString(row.Cells["ProductName"].Value);
                numSellingPrice.Value = DataConverter.ToDecimal(row.Cells["SellingPrice"].Value);
                numInventory.Value = DataConverter.ToInt(row.Cells["InventoryQuantity"].Value);
                chkIsActive.Checked = DataConverter.ToBoolean(row.Cells["IsActive"].Value);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product Code and Name are required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool success = productDal.AddProduct(
                    txtProductCode.Text.Trim(),
                    txtProductName.Text.Trim(),
                    numSellingPrice.Value,
                    (int)numInventory.Value,
                    chkIsActive.Checked
                );

                if (success)
                {
                    MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProductsGrid();
                }
                else
                {
                    MessageBox.Show("Failed to add product.", "Add Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1)
            {
                MessageBox.Show("Please select a product to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProductCode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product Code and Name are required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool success = productDal.UpdateProduct(
                    selectedProductId,
                    txtProductCode.Text.Trim(),
                    txtProductName.Text.Trim(),
                    numSellingPrice.Value,
                    (int)numInventory.Value,
                    chkIsActive.Checked
                );

                if (success)
                {
                    MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProductsGrid();
                }
                else
                {
                    MessageBox.Show("Failed to update product.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1)
            {
                MessageBox.Show("Please select a product to deactivate.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure you want to deactivate this product?", "Confirm Deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    productDal.DeleteProduct(selectedProductId);
                    MessageBox.Show("Product deactivated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProductsGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (allProductsTable == null) return;

            DataView dv = allProductsTable.DefaultView;
            string filter = txtSearch.Text.Trim();

            filter = filter.Replace("'", "''").Replace("%", "[%]").Replace("_", "[_]");

            if (!string.IsNullOrEmpty(filter))
            {
                try
                {
                    dv.RowFilter = string.Format("ProductName LIKE '%{0}%' OR ProductCode LIKE '%{0}%'", filter);
                }
                catch (Exception)
                {
                    dv.RowFilter = string.Empty;
                }
            }
            else
            {
                dv.RowFilter = string.Empty;
            }
        }
    }
}