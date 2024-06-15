using MacrosManagerIntegrationTests.DatabaseManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.IntegrationTests {
    internal class BiometricsLogsTests {

        public BiometricsLogsTests() {
            IntakeLogDatabaseManager.Instance.Clear();
        }


    }
}
