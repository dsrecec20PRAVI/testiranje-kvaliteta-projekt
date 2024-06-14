using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MacrosManagerIntegrationTests.DatabaseManagers
{
    internal class FoodDatabaseManager : DatabaseManager
    {
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword

        protected static string clearCommand = @"
            USE [RPP2324_T03_DB];
            IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Food]') AND type in (N'U'))
            DROP TABLE [dbo].[Food];
            SET ANSI_NULLS ON;
            SET QUOTED_IDENTIFIER ON;
            CREATE TABLE [dbo].[Food](
                [id] [int] IDENTITY(1,1) NOT NULL,
                [name] [varchar](100) NOT NULL,
                [isLiquid] [bit] NOT NULL,
                [isVerified] [bit] NOT NULL,
                [description] [text] NULL,
                CONSTRAINT [PK_Food] PRIMARY KEY CLUSTERED (
                    [id] ASC
                ) WITH (
                    PAD_INDEX = OFF,
                    STATISTICS_NORECOMPUTE = OFF,
                    IGNORE_DUP_KEY = OFF,
                    ALLOW_ROW_LOCKS = ON,
                    ALLOW_PAGE_LOCKS = ON
                )
            ) ON [PRIMARY];
            ";

        protected static string addMockDataCommand = @"
            USE [RPP2324_T03_DB];

            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('lasagne', 0, 0, 'Very nice');
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('Chicken', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('Beef', 0, 1, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('Benzin', 1, 0, 'veryy nice');
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('ProteinShake', 1, 1, 'Basic Protein Shake with water');
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('kA6iCjFDNN', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('FesFcrAYbE', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('XQreZK1odl', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('XQreZK1odl', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('Dhox1s34dU', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('DJsu11XwEp', 0, 0, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('hWbngOvgAm', 0, 1, NULL);
            INSERT INTO [dbo].[Food] ([name], [isLiquid], [isverified], [description]) VALUES ('Luk', 0, 0, 'Strong');
            ";

        protected override string ClearCommand => throw new NotImplementedException();

        protected override string AddMockDataCommand => throw new NotImplementedException();
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword
    }
}
