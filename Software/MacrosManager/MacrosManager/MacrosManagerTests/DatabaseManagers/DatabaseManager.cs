using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerTests.DatabaseManagers
{
    abstract internal class DatabaseManager
    {
        private static SqlConnection connection;
        protected static string clearCommand = @";";
        protected static string addMockDataCommand = @";";

        private static void Connect()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyAppModel"].ConnectionString;
            connection = new SqlConnection(connectionString);
            connection.Open();
        }

        private static void Disconnect()
        {
            if (connection != null && connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
                connection.Dispose();
                connection = null;
            }
        }

        private static void ExecuteSqlCommand(string sql)
        {
            Connect();

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }

            Disconnect();
        }

        public static void Clear()
        {
            ExecuteSqlCommand(clearCommand);
        }

        public static void AddMockData()
        {
            ExecuteSqlCommand(addMockDataCommand);
        }
    }
}
