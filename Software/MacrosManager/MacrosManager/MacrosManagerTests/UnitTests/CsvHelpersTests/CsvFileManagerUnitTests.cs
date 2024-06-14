using BusinessLayer.CsvConverters;
using BusinessLayer.FileManagers;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests.CsvHelpersTests
{
    public class CsvFileManagerUnitTests
    {
        [Fact]
        public void SaveFile_GivenACsvFileIsSavedToPath_LastSavePathIsCorrect()
        {
            // Arrange
            var fileManager = A.Fake<IFileManager>();
            var csvFileManager = new CsvFileManager(fileManager);
            string fileName = "testFile";
            string csvString = "1,John Doe\n2,Jane Smith";
            A.CallTo(() => fileManager.Save(A<string>._, A<string>._)).DoesNothing();
            var expectedSavePath = $"{AppDomain.CurrentDomain.BaseDirectory}\\{fileName}.csv";

            // Act
            csvFileManager.SaveFile(fileName, csvString);
            var lastSavePath = csvFileManager.GetLastSavePath();

            // Assert
            Assert.Equal(expectedSavePath, lastSavePath);
        }
    }
}
