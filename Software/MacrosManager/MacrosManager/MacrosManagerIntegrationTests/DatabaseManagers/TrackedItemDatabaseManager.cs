using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    internal class TrackedItemDatabaseManager : DatabaseManager
    {
        private static readonly TrackedItemDatabaseManager instance = new TrackedItemDatabaseManager();
        private TrackedItemDatabaseManager() { }
        public static TrackedItemDatabaseManager Instance => instance;
        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[TrackedItems] WHERE [id] > 6;
            ";

        protected override string AddMockDataCommand => @"
            USE [RPP2324_T03_DB];
            INSERT INTO [dbo].[TrackedItems] ([id], [name], [color], [idMeasuringUnit])
            VALUES (7, 'test', 'FFFFFF', 1);
        ";
    }
}
