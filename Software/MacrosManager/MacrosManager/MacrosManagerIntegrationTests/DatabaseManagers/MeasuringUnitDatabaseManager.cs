using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    internal class MeasuringUnitDatabaseManager : DatabaseManager
    {
        private static readonly MeasuringUnitDatabaseManager instance = new MeasuringUnitDatabaseManager();
        private MeasuringUnitDatabaseManager() { }
        public static MeasuringUnitDatabaseManager Instance => instance;
        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[MeasuringUnits] WHERE [id] > 7;
            ";

        protected override string AddMockDataCommand => @"
            USE [RPP2324_T03_DB];
            INSERT INTO [dbo].[MeasuringUnits] ([id], [name], [abbreviation])
            VALUES (8, 'test', 't');
            ";
    }
}
