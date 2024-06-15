using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    internal class UserServiceDatabaseManager: DatabaseManager
    {
        private static readonly UserServiceDatabaseManager instance = new UserServiceDatabaseManager();
        private UserServiceDatabaseManager() { }
        public static UserServiceDatabaseManager Instance => instance;

        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[Users] WHERE [id] > 26;
            ";

        protected override string AddMockDataCommand => @"
            USE [RPP2324_T03_DB];
            INSERT INTO [dbo].[Users] ([id], [username], [name], [email], [password], [sex], [dateOfBirth], [lastname], [isAdmin])
            VALUES (27, 'test', 'test', 'example@email.com', '9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08', 1, '2024-07-01', 'test', 0);
        ";
    }
}
