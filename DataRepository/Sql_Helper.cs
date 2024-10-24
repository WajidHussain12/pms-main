
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataRepository
{
    public class Sql_Helper
    {
        //this field gets initialized at Startup.cs
        public static string conStr;
        public static string billingConStr;

        public static MySqlConnection GetConnection()
        {
            try
            {
                MySqlConnection connection = new MySqlConnection(conStr);
                return connection;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public static MySqlConnection GetBillingConnection()
        {
            try
            {
                MySqlConnection billingConnection = new MySqlConnection(billingConStr);
                return billingConnection;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}
