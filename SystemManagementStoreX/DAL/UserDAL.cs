using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemManagementStoreX.BLL;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace SystemManagementStoreX.DAL
{
    public class UserDAL
    {
        public bool ValidateUser(string username, string password)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UserLogin", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                CurrentUser.UserID = (int)reader["UserID"];
                                CurrentUser.FullName = reader["FullName"].ToString();
                                CurrentUser.Role = reader["RoleName"].ToString();
                                CurrentUser.MustChangePassword = (bool)reader["MustChangePassword"];
                                CurrentUser.EmployeeID = (int)reader["EmployeeID"];
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("A critical error occurred while trying to log in:\n\n" + ex.Message,
                                "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("sp_ChangeUserPassword", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@OldPassword", oldPassword);
                    cmd.Parameters.AddWithValue("@NewPassword", newPassword);

                    conn.Open();
                    // SP trả về 1 nếu thành công, 0 nếu thất bại
                    int result = (int)cmd.ExecuteScalar();
                    return result == 1;
                }
            }
        }
    }
}
