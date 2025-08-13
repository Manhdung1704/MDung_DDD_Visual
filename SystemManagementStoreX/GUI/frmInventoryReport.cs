using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SystemManagementStoreX.DAL;

namespace SystemManagementStoreX.GUI
{
    public partial class frmInventoryReport : Form
    {
        private ProductDAL productDal = new ProductDAL();

        public frmInventoryReport()
        {
            InitializeComponent();
        }

        private void frmInventoryReport_Load(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                dgvReport.DataSource = productDal.GetInventoryReport();
                if (dgvReport.Columns["TotalStockValue"] != null)
                {
                    dgvReport.Columns["TotalStockValue"].DefaultCellStyle.Format = "N2";
                }
                if (dgvReport.Columns["CostPrice"] != null)
                {
                    dgvReport.Columns["CostPrice"].DefaultCellStyle.Format = "N2";
                }
                if (dgvReport.Columns["SellingPrice"] != null)
                {
                    dgvReport.Columns["SellingPrice"].DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReport();
        }
    }
}

