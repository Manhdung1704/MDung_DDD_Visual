using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemManagementStoreX.BLL
{
    public static class CurrentUser
    {
        public static int UserID { get; set; }
        public static int EmployeeID { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static bool MustChangePassword { get; set; }
    }
}
