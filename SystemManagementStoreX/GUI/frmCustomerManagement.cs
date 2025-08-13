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
    public partial class frmCustomerManagement : Form
    {
        private CustomerDAL customerDal = new CustomerDAL();
        private int selectedCustomerId = -1;

        public frmCustomerManagement()
        {
            InitializeComponent();
        }

        private void frmCustomerManagement_Load(object sender, EventArgs e)
        {
            LoadCustomersGrid();
            ClearForm();
            SetPermissions();
        }
        private void SetPermissions()
        {
            // Với form này, cả Admin và Sales đều có toàn quyền.
            // Logic chặn truy cập từ các vai trò khác đã nằm ở frmMain.
            // Vì vậy, tất cả các nút đều được bật.
            btnAdd.Enabled = true;
            btnUpdate.Enabled = true;
            btnClear.Enabled = true;
        }

        private void LoadCustomersGrid()
        {
            try
            {
                // Tạm thời ngắt sự kiện để tránh lỗi khi tải lại dữ liệu
                dgvCustomers.SelectionChanged -= dgvCustomers_SelectionChanged;

                dgvCustomers.DataSource = customerDal.GetCustomers();
                if (dgvCustomers.Columns["CustomerID"] != null)
                {
                    dgvCustomers.Columns["CustomerID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Gắn lại sự kiện
                dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;
                ClearForm(); // Xóa form sau khi tải xong
            }
        }

        private void ClearForm()
        {
            txtCustomerCode.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            selectedCustomerId = -1;
            dgvCustomers.ClearSelection();
            txtCustomerCode.Focus();
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvCustomers.SelectedRows[0];

                // Sử dụng helper để an toàn hơn
                selectedCustomerId = DataConverter.ToInt(row.Cells["CustomerID"].Value);
                txtCustomerCode.Text = DataConverter.ToString(row.Cells["CustomerCode"].Value);
                txtFullName.Text = DataConverter.ToString(row.Cells["FullName"].Value);
                txtPhone.Text = DataConverter.ToString(row.Cells["PhoneNumber"].Value);
                txtEmail.Text = DataConverter.ToString(row.Cells["Email"].Value);
                txtAddress.Text = DataConverter.ToString(row.Cells["Address"].Value);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerCode.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Customer Code and Full Name are required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool success = customerDal.AddCustomer(
                    txtCustomerCode.Text.Trim(),
                    txtFullName.Text.Trim(),
                    txtPhone.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtAddress.Text.Trim()
                );

                if (success)
                {
                    MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomersGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == -1)
            {
                MessageBox.Show("Please select a customer to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool success = customerDal.UpdateCustomer(
                    selectedCustomerId,
                    txtCustomerCode.Text.Trim(),
                    txtFullName.Text.Trim(),
                    txtPhone.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtAddress.Text.Trim()
                );

                if (success)
                {
                    MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomersGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Xóa sự kiện CellClick cũ và thay bằng SelectionChanged
        // Bạn cần vào file Designer của form và xóa dòng:
        // this.dgvCustomers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomers_CellClick);
        // và thêm dòng:
        // this.dgvCustomers.SelectionChanged += new System.EventHandler(this.dgvCustomers_SelectionChanged);
    }
}
