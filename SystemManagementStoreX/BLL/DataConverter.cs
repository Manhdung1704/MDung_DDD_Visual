using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemManagementStoreX.BLL
{
    public static class DataConverter
    {
        public static string ToString(object obj)
        {
            return obj == null || obj == DBNull.Value ? string.Empty : obj.ToString();
        }

        public static int ToInt(object obj)
        {
            if (obj == null || obj == DBNull.Value) return 0;
            int.TryParse(obj.ToString(), out int result);
            return result;
        }

        public static int ToInt(object obj, int defaultValue)
        {
            if (obj == null || obj == DBNull.Value) return defaultValue;
            if (int.TryParse(obj.ToString(), out int result))
            {
                return result;
            }
            return defaultValue;
        }

        public static decimal ToDecimal(object obj)
        {
            if (obj == null || obj == DBNull.Value) return 0;
            decimal.TryParse(obj.ToString(), out decimal result);
            return result;
        }

        public static bool ToBoolean(object obj)
        {
            if (obj == null || obj == DBNull.Value) return false;
            if (obj is bool) return (bool)obj;
            return obj.ToString() == "1" || obj.ToString().ToLower() == "true";
        }

        public static DateTime ToDateTime(object obj)
        {
            if (obj == null || obj == DBNull.Value) return DateTime.MinValue;
            DateTime.TryParse(obj.ToString(), out DateTime result);
            return result;
        }
    }
}
