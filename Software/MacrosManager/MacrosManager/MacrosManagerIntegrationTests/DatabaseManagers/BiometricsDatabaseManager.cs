using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    internal class BiometricsDatabaseManager : DatabaseManager
    {
        private static readonly BiometricsDatabaseManager instance = new BiometricsDatabaseManager();
        private BiometricsDatabaseManager() { }
        public static BiometricsDatabaseManager Instance => instance;


#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        protected override string ClearCommand => @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[Biometrics] WHERE [id] > 6;
            ";

        protected override string AddMockDataCommand => @"
            ;
            ";
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword
    }
}
