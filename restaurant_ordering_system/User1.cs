using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace restaurant_ordering_system.Models
{
    public class User
    {
        internal string address;

        public int id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string email { get; set; }
        public string contact { get; set; }
        public string password { get; set; }
    }

    public static class UserSession
    {
        public static int id { get; set; }
        public static string firstname { get; set; }
        public static string lastname { get; set; }
        public static string email { get; set; }
        public static string contact { get; set; }
        public static string address { get; set; }
    }
    public class Order
    {
        public int id { get; set; }
        public int user_id { get; set; }
        public string product_name { get; set; }
        public int product_price { get; set; }
        public int product_count { get; set; }
        public string portion { get; set; }
        public string product_instruction { get; set; }
    }


}
