using System;

namespace MacrosManagerIntegrationTests.DatabaseManagers {
    internal class IntakeLogDatabaseManager : DatabaseManager {
        private static readonly IntakeLogDatabaseManager instance = new IntakeLogDatabaseManager();

        // Private constructor to prevent instantiation
        private IntakeLogDatabaseManager() { }

        public static IntakeLogDatabaseManager Instance => instance;

        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[IntakeLogs] WHERE [id] > 118;
            ";

        protected override string AddMockDataCommand => @"
            USE [RPP2324_T03_DB];
            INSERT INTO [dbo].[IntakeLogs] ([id], [intakeTime], [amount], [idTrackedItem], [idFood], [idUser], [idIntakeType])
            VALUES
            (119, '2024-01-01 08:00:00', 150, 1, 1, 1, 1),
            (120, '2024-01-01 12:00:00', 200, 2, 2, 2, 2),
            (121, '2024-01-01 18:00:00', 250, 3, 3, 3, 3),
            (122, '2024-01-02 08:00:00', 300, 4, 4, 4, 4),
            (123, '2024-01-02 12:00:00', 350, 5, 5, 5, 5);
            ";
    }
}
