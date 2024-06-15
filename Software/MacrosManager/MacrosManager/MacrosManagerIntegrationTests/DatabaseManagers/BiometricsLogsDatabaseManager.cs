using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers {
    internal class BiometricsLogsDatabaseManager : DatabaseManager {
        private static readonly BiometricsLogsDatabaseManager instance = new BiometricsLogsDatabaseManager();

        // Private constructor to prevent instantiation
        private BiometricsLogsDatabaseManager() { }

        public static BiometricsLogsDatabaseManager Instance => instance;

        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[BiometricsLogs] WHERE [id] > 479;
            ";

        protected override string AddMockDataCommand => @"
        USE [RPP2324_T03_DB];
        INSERT INTO [dbo].[BiometricsLogs] ([id], [date], [value], [idUser], [idBiometrics]) VALUES
        (480, '2024-01-01', 70.5, 13, 1),
        (481, '2024-01-02', 71.0, 13, 1),
        (482, '2024-01-03', 70.8, 13, 1),
        (483, '2024-01-01', 180, 13, 2),
        (484, '2024-01-02', 181, 13, 2)
        ";
    }
}
