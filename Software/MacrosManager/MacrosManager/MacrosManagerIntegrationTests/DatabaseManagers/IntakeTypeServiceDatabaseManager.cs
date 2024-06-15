using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    internal class IntakeTypeServiceDatabaseManager : DatabaseManager
    {
        private static readonly IntakeTypeServiceDatabaseManager instance = new IntakeTypeServiceDatabaseManager();
        private IntakeTypeServiceDatabaseManager() { }
        public static IntakeTypeServiceDatabaseManager Instance => instance;

        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[IntakeTypes] WHERE [id] > 2;
            ";

        protected override string AddMockDataCommand => @"
            USE [RPP2324_T03_DB];
            INSERT INTO [dbo].[IntakeTypes] ([id], [type]) VALUES (3, 'Test');
        ";

    }
}
