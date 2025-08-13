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
    public partial class frmDashboard : Form
    {
        private readonly SaleDAL saleDal = new SaleDAL();

        public frmDashboard()
        {
            InitializeComponent();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {CurrentUser.FullName}!";
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                using (var reader = saleDal.GetDashboardStats())
                {
                    if (reader.Read())
                    {
                        lblRevenueToday.Text = DataConverter.ToDecimal(reader["TotalRevenueToday"]).ToString("N0") + " VND";
                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        lblOrdersToday.Text = DataConverter.ToString(reader["OrdersToday"]);
                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        lblLowStock.Text = DataConverter.ToString(reader["LowStockProducts"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load dashboard data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Đặt giá trị mặc định khi có lỗi
                lblRevenueToday.Text = "N/A";
                lblOrdersToday.Text = "N/A";
                lblLowStock.Text = "N/A";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }
    }
}
