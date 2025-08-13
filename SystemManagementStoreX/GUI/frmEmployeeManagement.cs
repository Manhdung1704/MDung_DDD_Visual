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
    public partial class frmEmployeeManagement : Form
    {
        private EmployeeDAL employeeDal = new EmployeeDAL();
        private int selectedEmployeeId = -1;

        public frmEmployeeManagement()
        {
            InitializeComponent();
        }

        private void frmEmployeeManagement_Load(object sender, EventArgs e)
        {
            LoadRolesComboBox();
            LoadEmployeesGrid();
        }

        private void LoadEmployeesGrid()
        {
            try
            {
                dgvEmployees.SelectionChanged -= dgvEmployees_SelectionChanged;

                dgvEmployees.DataSource = employeeDal.GetEmployeesWithAccounts();
                if (dgvEmployees.Columns["EmployeeID"] != null) dgvEmployees.Columns["EmployeeID"].Visible = false;
                if (dgvEmployees.Columns["UserID"] != null) dgvEmployees.Columns["UserID"].Visible = false;
                if (dgvEmployees.Columns["RoleID"] != null) dgvEmployees.Columns["RoleID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employees: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dgvEmployees.SelectionChanged += dgvEmployees_SelectionChanged;
                ClearForm();
            }
        }

        private void LoadRolesComboBox()
        {
            try
            {
                cboRole.DataSource = employeeDal.GetRoles();
                cboRole.DisplayMember = "RoleName";
                cboRole.ValueMember = "RoleID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading roles: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtEmployeeCode.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            dtpHireDate.Value = DateTime.Now;
            chkIsActive.Checked = true;

            selectedEmployeeId = -1;
            dgvEmployees.ClearSelection();

            // Reset và vô hiệu hóa groupbox tài khoản
            gbAccount.Enabled = false;
            txtUsername.Clear();
            txtUsername.ReadOnly = false;
            txtPassword.Clear();
            txtPassword.Enabled = true;
            cboRole.SelectedIndex = -1;
            btnCreateAccount.Enabled = false;
            btnCreateAccount.Text = "Create Account";

            txtEmployeeCode.Focus();
        }

        private void dgvEmployees_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvEmployees.SelectedRows[0];
                selectedEmployeeId = DataConverter.ToInt(row.Cells["EmployeeID"].Value);

                txtEmployeeCode.Text = DataConverter.ToString(row.Cells["EmployeeCode"].Value);
                txtFirstName.Text = DataConverter.ToString(row.Cells["FirstName"].Value);
                txtLastName.Text = DataConverter.ToString(row.Cells["LastName"].Value);
                dtpHireDate.Value = DataConverter.ToDateTime(row.Cells["HireDate"].Value);
                chkIsActive.Checked = DataConverter.ToBoolean(row.Cells["IsActive"].Value);

                // Kích hoạt groupbox tài khoản để người dùng thấy thông tin
                gbAccount.Enabled = true;

                // Kiểm tra xem nhân viên đã có tài khoản chưa (dựa vào cột Username)
                if (row.Cells["Username"].Value != DBNull.Value && !string.IsNullOrEmpty(row.Cells["Username"].Value.ToString()))
                {
                    // --- ĐÃ CÓ TÀI KHOẢN ---
                    txtUsername.Text = DataConverter.ToString(row.Cells["Username"].Value);
                    txtUsername.ReadOnly = true; // Không cho sửa username

                    txtPassword.Clear();
                    txtPassword.Enabled = false; // Không cho nhập mật khẩu mới ở đây

                    cboRole.SelectedValue = DataConverter.ToInt(row.Cells["RoleID"].Value, -1);

                    btnCreateAccount.Text = "Account Exists";
                    btnCreateAccount.Enabled = false; // Vô hiệu hóa nút tạo
                }
                else
                {
                    // --- CHƯA CÓ TÀI KHOẢN ---
                    txtUsername.Text = "";
                    txtUsername.ReadOnly = false; // Cho phép nhập username

                    txtPassword.Clear();
                    txtPassword.Enabled = true; // Cho phép nhập mật khẩu

                    cboRole.SelectedIndex = -1;

                    btnCreateAccount.Text = "Create Account";
                    btnCreateAccount.Enabled = true; // Cho phép tạo tài khoản
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeCode.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Employee Code, First Name and Last Name are required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int newEmployeeId = employeeDal.AddEmployee(
                    txtEmployeeCode.Text.Trim(),
                    txtFirstName.Text.Trim(),
                    txtLastName.Text.Trim(),
                    dtpHireDate.Value,
                    chkIsActive.Checked
                );

                if (newEmployeeId > 0)
                {
                    MessageBox.Show("Employee added successfully. You can now select them from the list to create an account.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployeesGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == -1)
            {
                MessageBox.Show("Please select an employee to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                bool success = employeeDal.UpdateEmployee(
                    selectedEmployeeId,
                    txtEmployeeCode.Text.Trim(),
                    txtFirstName.Text.Trim(),
                    txtLastName.Text.Trim(),
                    dtpHireDate.Value,
                    chkIsActive.Checked
                );

                if (success)
                {
                    MessageBox.Show("Employee information updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployeesGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == -1)
            {
                MessageBox.Show("Please select an employee first.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || cboRole.SelectedValue == null)
            {
                MessageBox.Show("Username, Password, and Role are required to create an account.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                bool success = employeeDal.CreateUserAccount(
                    selectedEmployeeId,
                    txtUsername.Text.Trim(),
                    txtPassword.Text,
                    (int)cboRole.SelectedValue
                );

                if (success)
                {
                    MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    int currentRow = dgvEmployees.SelectedRows.Count > 0 ? dgvEmployees.SelectedRows[0].Index : -1;
                    LoadEmployeesGrid();
                    if (currentRow != -1 && dgvEmployees.Rows.Count > currentRow)
                    {
                        dgvEmployees.ClearSelection();
                        dgvEmployees.Rows[currentRow].Selected = true;
                    }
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}
