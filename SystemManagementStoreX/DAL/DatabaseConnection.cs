using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace SystemManagementStoreX.DAL
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString = @"Data Source=.\SQLEXPRESS;
            Initial Catalog=StoreX_PlainTextDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
