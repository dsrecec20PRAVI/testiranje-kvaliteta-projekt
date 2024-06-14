using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseHelpers
{
    public class FoodDatabaseHelper
    {
        private static SqlConnection _connection;
        public static void ResetDatabase()
        {
            Connect();

            ResetFood();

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

        private static void ResetFood()
        {
            DropTableFood();
            InserDefaultData();
        }

        private static void InserDefaultData()
        {
            string sqlScript = @"
            USE [RPP2324_T03_DB];

            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('lasagne', 0, 0, 'Very nice');
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('Chicken', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('Beef', 0, 1, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('Benzin', 1, 0, 'veryy nice');
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('ProteinShake', 1, 1, 'Basic Protein Shake with water');
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('kA6iCjFDNN', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('FesFcrAYbE', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('XQreZK1odl', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('XQreZK1odl', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('Dhox1s34dU', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('DJsu11XwEp', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('hWbngOvgAm', 0, 1, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('Luk', 0, 0, 'Strong');
            ";
            ExecuteSqlCommand(sqlScript);
        }

        private static void DropTableFood()
        {
            string sqlScript = @"
            USE [RPP2324_T03_DB];
            IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Food]') AND type in (N'U'))
            DROP TABLE [dbo].[Food];
            SET ANSI_NULLS ON;
            SET QUOTED_IDENTIFIER ON;
            CREATE TABLE [dbo].[Food](
                [id] [int] IDENTITY(1,1) NOT NULL,
                [name] [varchar](100) NOT NULL,
                [isLiquid] [bit] NOT NULL,
                [isVerified] [bit] NOT NULL,
                [description] [text] NULL,
                CONSTRAINT [PK_Food] PRIMARY KEY CLUSTERED (
                    [id] ASC
                ) WITH (
                    PAD_INDEX = OFF,
                    STATISTICS_NORECOMPUTE = OFF,
                    IGNORE_DUP_KEY = OFF,
                    ALLOW_ROW_LOCKS = ON,
                    ALLOW_PAGE_LOCKS = ON
                )
            ) ON [PRIMARY];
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

        private static void Connect()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyAppModel"].ConnectionString;
            _connection = new SqlConnection(connectionString);
            _connection.Open();
        }
    }
}
