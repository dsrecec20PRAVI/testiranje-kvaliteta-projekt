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
            ";
    }
}
