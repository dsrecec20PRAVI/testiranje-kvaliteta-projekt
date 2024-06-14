using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseHelpers
{
    public class UserFavoritesDatabaseHelper
    {
        private static SqlConnection _connection;

        public static void ResetDatabase()
        {
            Connect();

            ResetUserFavorites();

            Disconnect();
        }

        private static void Disconnect()
        {
            if (_connection != null && _connection.State == System.Data.ConnectionState.Open)
            {
                _connection.Close();
                _connection.Dispose();
                _connection = null;
            }
        }

        private static void Connect()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyAppModel"].ConnectionString;
            _connection = new SqlConnection(connectionString);
            _connection.Open();
        }

        private static void InserDefaultData()
        {
            string sqlScript = @"
            USE [RPP2324_T03_DB];

            INSERT INTO [dbo].[UserFavorites] ([idUser], [idFood], [dateAdded]) VALUES (13, 1, '2024-04-10');
            INSERT INTO [dbo].[UserFavorites] ([idUser], [idFood], [dateAdded]) VALUES (13, 3, '2024-06-12');
            INSERT INTO [dbo].[UserFavorites] ([idUser], [idFood], [dateAdded]) VALUES (13, 4, '2024-04-10');
            INSERT INTO [dbo].[UserFavorites] ([idUser], [idFood], [dateAdded]) VALUES (19, 3, '2024-01-30');
            INSERT INTO [dbo].[UserFavorites] ([idUser], [idFood], [dateAdded]) VALUES (21, 8, '2024-04-14');
            INSERT INTO [dbo].[UserFavorites] ([idUser], [idFood], [dateAdded]) VALUES (22, 6, '2024-04-15');
            ";
            ExecuteSqlCommand(sqlScript);
        }

        private static void ExecuteSqlCommand(string sqlScript)
        {
            using (SqlCommand command = new SqlCommand(sqlScript, _connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static void DropTableUserFavorites()
        {
            string sqlScript = @"
            USE [RPP2324_T03_DB];
            IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserFavorites]') AND type in (N'U'))
            DROP TABLE [dbo].[UserFavorites];
            SET ANSI_NULLS ON;
            SET QUOTED_IDENTIFIER ON;
            CREATE TABLE [dbo].[UserFavorites](
                [Id] [int] IDENTITY(1,1) NOT NULL,
                [idUser] [int] NOT NULL,
                [idFood] [int] NOT NULL,
                [dateAdded] [date] NOT NULL,
                CONSTRAINT [PK_UserFavorites] PRIMARY KEY CLUSTERED (
                [Id] ASC
            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
            ) ON [PRIMARY];
            ";
            ExecuteSqlCommand(sqlScript);
        }

        private static void ResetUserFavorites()
        {
            DropTableUserFavorites();
            InserDefaultData();
        }

    }
}
