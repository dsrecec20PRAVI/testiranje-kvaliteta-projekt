using MacrosManagerIntegrationTests.DatabaseManagers.MacrosManagerIntegrationTests.DatabaseManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    internal class IntakeGoalDatabaseManager : DatabaseManager
    {
        private static readonly IntakeGoalDatabaseManager instance = new IntakeGoalDatabaseManager();
        private IntakeGoalDatabaseManager() { }
        public static IntakeGoalDatabaseManager Instance => instance;

#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[IntakeGoals];
            ";

        protected override string AddMockDataCommand => @"
            USE [RPP2324_T03_DB];
            INSERT INTO [dbo].[IntakeGoals] ([id], [idTrackedItem], [idUser], [amount], [intakeDate], [endDate], [idGoalExpectation])
            VALUES (10, 5, 13, 2000.000, '2024-01-29', '2024-07-01', 3),
                   (12, 4, 13, 55.000, '2024-01-29', '2024-02-29', 1),
                   (15, 6, 13, 2300.000, '2024-01-30', '2024-03-31', 3),
                   (16, 3, 13, 20.000, '2024-01-30', '2024-05-10', 2),
                   (17, 5, 19, 2000.000, '2024-04-12', '2025-12-25', 3),
                   (18, 5, 20, 2000.000, '2024-04-12', '2024-05-12', 3),
                   (19, 5, 26, 2000.000, '2024-04-16', '2025-12-25', 3),
                   (32, 2, 13, 500.000, '2024-04-20', '2024-05-20', 3),
                   (33, 6, 13, 2500.000, '2024-04-24', '2024-05-31', 2);
            ";
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword
    }
}
