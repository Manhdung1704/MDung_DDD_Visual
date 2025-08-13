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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblUserInfo.Text = $"User: {CurrentUser.FullName}";
            lblRoleInfo.Text = $"Role: {CurrentUser.Role}";

            SetPermissions();

            if (CurrentUser.MustChangePassword)
            {
                MessageBox.Show("You must change your password before continuing.", "Password Change Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                using (var changePasswordForm = new frmChangePassword())
                {
                    changePasswordForm.ShowDialog(this);
                }
            }

            // Mở form Dashboard khi khởi động
            OpenForm<frmDashboard>();
        }

        private void SetPermissions()
        {
            // Mặc định vô hiệu hóa tất cả các mục menu có thể bị hạn chế
            productManagementToolStripMenuItem.Enabled = false;
            employeeManagementToolStripMenuItem.Enabled = false;
            customerManagementToolStripMenuItem.Enabled = false;
            createSalesOrderToolStripMenuItem.Enabled = false;
            stockImportToolStripMenuItem.Enabled = false;
            salesReportToolStripMenuItem.Enabled = false;
            inventoryReportToolStripMenuItem.Enabled = false;

            // Bật các mục dựa trên vai trò
            string userRole = CurrentUser.Role.ToLower();

            if (userRole == "admin")
            {
                // Admin có toàn quyền
                productManagementToolStripMenuItem.Enabled = true;
                employeeManagementToolStripMenuItem.Enabled = true;
                customerManagementToolStripMenuItem.Enabled = true;
                createSalesOrderToolStripMenuItem.Enabled = true;
                stockImportToolStripMenuItem.Enabled = true;
                salesReportToolStripMenuItem.Enabled = true;
                inventoryReportToolStripMenuItem.Enabled = true;
            }
            else if (userRole == "sales")
            {
                // Nhân viên bán hàng
                productManagementToolStripMenuItem.Enabled = true; // Có thể xem sản phẩm
                customerManagementToolStripMenuItem.Enabled = true; // Quản lý khách hàng
                createSalesOrderToolStripMenuItem.Enabled = true; // Tạo đơn hàng
                salesReportToolStripMenuItem.Enabled = true; // Xem báo cáo bán hàng
                inventoryReportToolStripMenuItem.Enabled = true; // Xem báo cáo tồn kho
            }
            else if (userRole == "warehouse")
            {
                // Nhân viên kho
                productManagementToolStripMenuItem.Enabled = true; // Có thể xem sản phẩm
                stockImportToolStripMenuItem.Enabled = true; // Nhập kho
                inventoryReportToolStripMenuItem.Enabled = true; // Xem báo cáo tồn kho
            }
        }

        // --- Mở form (helper method để tránh trùng lặp code) ---
        private void OpenForm<T>() where T : Form, new()
        {
            foreach (Form form in MdiChildren)
            {
                if (form is T)
                {
                    form.Activate();
                    return;
                }
            }
            T newForm = new T();
            newForm.MdiParent = this;
            newForm.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
            this.Hide();
            frmLogin loginForm = new frmLogin();
            loginForm.Show();
            // Đóng form main sau khi logout để giải phóng tài nguyên
            this.Close();
        }

        private void changePasswordToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            using (var changePasswordForm = new frmChangePassword())
            {
                changePasswordForm.ShowDialog(this);
            }
        }

        // --- Sử dụng helper method cho tất cả các menu item ---
        private void productManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<frmProductManagement>();
        }

        private void createSalesOrderToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OpenForm<frmCreateSaleOrder>();
        }

        private void stockImportToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OpenForm<frmStockImport>();
        }

        private void inventoryReportToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OpenForm<frmInventoryReport>();
        }

        private void salesReportToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OpenForm<frmSalesReport>();
        }

        private void employeeManagementToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OpenForm<frmEmployeeManagement>();
        }

        private void customerManagementToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OpenForm<frmCustomerManagement>();
        }
    }
}
