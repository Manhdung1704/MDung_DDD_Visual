using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemManagementStoreX.DAL
{
    public class SaleDAL
    {
        public bool CreateSale(int customerId, int employeeId, DataTable productList)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("sp_CreateSale", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                    // Thêm Table-Valued Parameter
                    SqlParameter tvpParam = cmd.Parameters.AddWithValue("@Products", productList);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "dbo.ProductListType"; // Phải khớp với tên type trong SQL

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
        public DataTable GetSalesReport(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("sp_Report_SalesByProduct", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        public IDataReader GetDashboardStats()
        {
            SqlConnection conn = DatabaseConnection.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_GetDashboardStats", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            // Sử dụng CommandBehavior.CloseConnection để tự động đóng connection khi reader bị đóng
            return cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }
    }
}
