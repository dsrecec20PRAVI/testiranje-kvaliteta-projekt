using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    internal class FoodDatabaseManager : DatabaseManager
    {
        private static readonly FoodDatabaseManager instance = new FoodDatabaseManager();
        private FoodDatabaseManager() { }
        public static FoodDatabaseManager Instance => instance;

        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[Foods] WHERE [id] > 15;
            ";

        protected override string AddMockDataCommand => @"
            USE [RPP2324_T03_DB];
            INSERT INTO [dbo].[Foods] ([id], [name], [isLiquid], [isverified], [description])
            VALUES (16, 'Test', 0, 1, 'Test');
        ";
    }
}
