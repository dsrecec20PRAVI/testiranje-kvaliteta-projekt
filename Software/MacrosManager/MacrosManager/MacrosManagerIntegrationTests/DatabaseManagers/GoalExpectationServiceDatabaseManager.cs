using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    internal class GoalExpectationServiceDatabaseManager : DatabaseManager
    {
        private static readonly GoalExpectationServiceDatabaseManager instance = new GoalExpectationServiceDatabaseManager();
        private GoalExpectationServiceDatabaseManager() { }
        public static GoalExpectationServiceDatabaseManager Instance => instance;

        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[GoalExpectations] WHERE [id] > 3;
            ";

        protected override string AddMockDataCommand => @"
            USE [RPP2324_T03_DB];
            INSERT INTO [dbo].[GoalExpectations] ([id], [name], [description]) VALUES (4, 'Testic', 'Testic');
        ";
    }
}
