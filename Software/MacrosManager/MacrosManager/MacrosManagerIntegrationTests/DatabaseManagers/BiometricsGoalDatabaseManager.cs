using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace MacrosManagerIntegrationTests.DatabaseManagers
    {
        internal class BiometricsGoalDatabaseManager : DatabaseManager
        {

            private static readonly BiometricsGoalDatabaseManager instance = new BiometricsGoalDatabaseManager();
            private BiometricsGoalDatabaseManager() { }
            public static BiometricsGoalDatabaseManager Instance => instance;
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
            protected override string ClearCommand => @"
                USE [RPP2324_T03_DB];
                DELETE FROM [dbo].[BiometricsGoals];
                ";

            protected override string AddMockDataCommand => @"
                USE [RPP2324_T03_DB];
                INSERT INTO [dbo].[BiometricsGoals] ([id], [idGoal], [idUser], [idBiometrics], [isActive], [endAmount], [completionDate], [startingnDate])
                VALUES (7, 2, 13, 1, 0, 80, '2024-07-01'),
                       (8, 2, 13, 5, 0, 80, '2024-07-01'),
                       (11, 2, 13, 6, 0, 10, '2024-05-23'),
                       (12, 2, 20, 5, 0, 50, '2025-12-25'),
                       (13, 1, 21, 1, 0, 88, '2024-05-12'),
                       (14, 2, 26, 5, 0, 40, '2025-12-25');
                ";
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword
        }
    }

}
