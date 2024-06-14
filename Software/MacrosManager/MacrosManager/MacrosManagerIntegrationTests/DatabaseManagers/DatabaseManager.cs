using System;
using System.Configuration;
using System.Data.SqlClient;

namespace MacrosManagerIntegrationTests.DatabaseManagers {
    /// <summary>
    /// Abstract class that manages database connections and operations for testing purposes. (vdraganic21)
    /// </summary>
    internal abstract class DatabaseManager {
        private SqlConnection connection;

        protected abstract string ClearCommand { get; }
        protected abstract string AddMockDataCommand { get; }

        private void Connect() {
            string connectionString = ConfigurationManager.ConnectionStrings["MyAppModel"].ConnectionString;
            connection = new SqlConnection(connectionString);
            connection.Open();
        }

        private void Disconnect() {
            if (connection != null && connection.State == System.Data.ConnectionState.Open) {
                connection.Close();
                connection.Dispose();
                connection = null;
            }
        }

        private void ExecuteSqlCommand(string sql) {
            Connect();

            using (SqlCommand command = new SqlCommand(sql, connection)) {
                command.ExecuteNonQuery();
            }

            Disconnect();
        }

        /// <summary>
        /// Clears the database using the predefined clear command. (vdraganic21)
        /// </summary>
        public void Clear() {
            ExecuteSqlCommand(ClearCommand);
        }

        /// <summary>
        /// Adds mock data to the database using the predefined add mock data command. (vdraganic21)
        /// </summary>
        public void AddMockData() {
            ExecuteSqlCommand(AddMockDataCommand);
        }
    }
}
