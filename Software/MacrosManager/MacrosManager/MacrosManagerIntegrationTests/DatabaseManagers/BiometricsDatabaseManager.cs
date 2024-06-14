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
            USE [RPP2324_T03_DB];
            INSERT INTO [dbo].[Biometrics] ([id], [name], [description], [idMeasuringUnit]) VALUES (1, 'Weight', 'B391DF', NULL, 2);
            INSERT INTO [dbo].[Biometrics] ([id], [name], [description], [idMeasuringUnit]) VALUES (2, 'Height', '266DC1', NULL, 2);
            INSERT INTO [dbo].[Biometrics] ([id], [name], [description], [idMeasuringUnit]) VALUES (3, 'Waist circumference', 'C24DBE', NULL, 2);
            INSERT INTO [dbo].[Biometrics] ([id], [name], [description], [idMeasuringUnit]) VALUES (4, 'Biceps circumference', '13219F', NULL, 2);
            INSERT INTO [dbo].[Biometrics] ([id], [name], [description], [idMeasuringUnit]) VALUES (5, 'Bench press', 'D37B3A', NULL, 2);
            INSERT INTO [dbo].[Biometrics] ([id], [name], [description], [idMeasuringUnit]) VALUES (6, 'Pull ups', 'E5C552', NULL, 2);
            ";
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword
    }
}
