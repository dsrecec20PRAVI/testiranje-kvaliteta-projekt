using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers {
    internal class NutrientFoodAssociationDatabaseManager : DatabaseManager {
        private static readonly NutrientFoodAssociationDatabaseManager instance = new NutrientFoodAssociationDatabaseManager();

        // Private constructor to prevent instantiation
        private NutrientFoodAssociationDatabaseManager() { }

        public static NutrientFoodAssociationDatabaseManager Instance => instance;

        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[NutrientFoodAssociations] WHERE [amount] > 100000;
            ";

        protected override string AddMockDataCommand => @"
        USE [RPP2324_T03_DB];
        INSERT INTO [dbo].[NutrientFoodAssociations] ([idTrackedItem], [idFood], [amount]) VALUES
        (4, 7, 100001),
        (4, 8, 100002),
        (5, 9, 100003),
        (5, 10, 100004),
        (5, 11, 100005);
        ";
    }
}
