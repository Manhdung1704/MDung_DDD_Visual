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
    public partial class frmStockImport : Form
    {
        private ProductDAL productDal = new ProductDAL();

        public frmStockImport()
        {
            InitializeComponent();
        }

        private void frmStockImport_Load(object sender, EventArgs e)
        {
            LoadProductsComboBox();
            LoadImportHistoryGrid();
        }

        private void LoadProductsComboBox()
        {
            try
            {
                // Lấy tất cả sản phẩm, không chỉ sản phẩm còn hàng
                // SP sp_GetProducts trả về tất cả sản phẩm
                DataTable dt = productDal.GetProducts();

                // Tạo cột DisplayMember động
                dt.Columns.Add("DisplayName", typeof(string), "ProductName + ' (Current Stock: ' + InventoryQuantity + ')'");

                cboProducts.DataSource = dt;
                cboProducts.DisplayMember = "DisplayName";
                cboProducts.ValueMember = "ProductID";
                cboProducts.SelectedIndex = -1; // Để trống lúc đầu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadImportHistoryGrid()
        {
            try
            {
                dgvImportHistory.DataSource = productDal.GetStockImportHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading import history: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (cboProducts.SelectedValue == null)
            {
                MessageBox.Show("Please select a product to import stock.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = (int)cboProducts.SelectedValue;
            int quantity = (int)numQuantity.Value;
            int employeeId = CurrentUser.EmployeeID; // Lấy ID nhân viên đang đăng nhập

            try
            {
                bool success = productDal.ImportStock(productId, quantity, employeeId);

                if (success)
                {
                    MessageBox.Show("Stock imported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Tải lại dữ liệu
                    LoadProductsComboBox();
                    LoadImportHistoryGrid();
                    numQuantity.Value = 1; // Reset số lượng
                }
                else
                {
                    MessageBox.Show("Failed to import stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
