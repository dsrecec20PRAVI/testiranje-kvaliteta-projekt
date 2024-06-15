using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    internal class UserFavoritesServiceDatabaseManager : DatabaseManager
    {
        private static readonly UserFavoritesServiceDatabaseManager instance = new UserFavoritesServiceDatabaseManager();
        private UserFavoritesServiceDatabaseManager() { }
        public static UserFavoritesServiceDatabaseManager Instance => instance;

        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[UserFavorites] WHERE [Id] > 6;
            DBCC CHECKIDENT ('[dbo].[UserFavorites]', RESEED, 6);
            ";

        protected override string AddMockDataCommand => @"
            USE [RPP2324_T03_DB];
            INSERT INTO [dbo].[UserFavorites] ([idUser], [idFood], [dateAdded]) VALUES (18, 5, '2024-07-01');
        ";
    }
}
