using MacrosManagerIntegrationTests.DatabaseManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.IntegrationTests {
    public class NutrientFoodAssociationTests {

        public NutrientFoodAssociationTests() {
            NutrientFoodAssociationDatabaseManager.Instance.Clear();
        }
    }
}
