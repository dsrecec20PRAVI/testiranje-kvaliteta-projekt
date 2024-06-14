using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    internal class BiometricsDatabaseManager : DatabaseManager
    {
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        protected static string clearCommand = @"
            USE [RPP2324_T03_DB];
            DELETE FROM [dbo].[Biometrics] WHERE [id] > 6;
            ";

        protected static string addMockDataCommand = @"
            ;
            ";
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword
    }
}
