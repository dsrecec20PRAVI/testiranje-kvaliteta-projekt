using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    /// <summary>
    /// Abstract class that manages database connections and operations for testing purposes. (vdraganic21)
    /// </summary>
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

        /// <summary>
        /// Clears the database using the predefined clear command. (vdraganic21)
        /// </summary>
        public static void Clear()
        {
            ExecuteSqlCommand(clearCommand);
        }

        /// <summary>
        /// Adds mock data to the database using the predefined add mock data command. (vdraganic21)
        /// </summary>
        public static void AddMockData()
        {
            ExecuteSqlCommand(addMockDataCommand);
        }
    }
}
