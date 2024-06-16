using BusinessLayer.Calculators;
using ScottPlot.TickGenerators.TimeUnits;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;
using Windows.UI.Xaml.Controls;
using Xunit;

namespace MacrosManagerUnitTests.UnitTests.Calculators
{
    public class MacrosCalculatorTests
    {
        MacrosCalculator macrosCalculator;

        public MacrosCalculatorTests()
        {
            this.macrosCalculator = new MacrosCalculator();
        }

        [Fact]
        public void MacrosCalculator_GivenNoDataIsGivenInTheConstructor_MacrosCalculatorClassIsInitialized()
        {
            // Arrange

            // Act
            var exception = Record.Exception(() =>
            {
                var macrosCalculator = new MacrosCalculator();
            });

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void MacrosCalculator_GivenDataIsGivenInTheConstructor_MacrosCalculatorClassIsInitialized()
        {
            // Arrange
            var weight = 75;
            var height = 175;
            var age = 22;
            var sex = true;
            var lifestyle = Lifestyle.ModeratelyActive;

            // Act
            var exception = Record.Exception(() =>
            {
                var macrosCalculator = new MacrosCalculator(weight, height, age, sex, lifestyle);
            });

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void GetTdee_GivenCalculatorHasNoDataAndGetTdeeIsCalled_ReturnsZero()
        {
            //Arrange
            var expectedResult = 0;

            //Act
            var result = macrosCalculator.GetTdee();

            //Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GetTdee_GivenCalculatorHasNoDataAndGetCarbsIsCalled_ReturnsZero()
        {
            //Arrange
            var expectedResult = 0;

            //Act
            var result = macrosCalculator.GetCarbs();

            //Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GetTdee_GivenCalculatorHasNoDataAndGetProteinIsCalled_ReturnsZero()
        {
            //Arrange
            var expectedResult = 0;

            //Act
            var result = macrosCalculator.GetProtein();

            //Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GetTdee_GivenCalculatorHasNoDataAndGetFatIsCalled_ReturnsZero()
        {
            //Arrange
            var expectedResult = 0;

            //Act
            var result = macrosCalculator.GetFat();

            //Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GetTdee_GivenCalculatorHasNoDataAndGetFiberIsCalled_ReturnsZero()
        {
            //Arrange
            var expectedResult = 0;

            //Act
            var result = macrosCalculator.GetFiber();

            //Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GetTdee_GivenCalculatorHasNoDataAndGetWaterIsCalled_ReturnsZero()
        {
            //Arrange
            var expectedResult = 0;

            //Act
            var result = macrosCalculator.GetWater();

            //Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void MacrosManager_GivenNegativeValuesArePassedInTheConstructor_AttributesGetSetToZero()
        {
            //Arrange
            macrosCalculator = new MacrosCalculator(-1, -1, -1, true, Lifestyle.LightlyActive);

            //Act
            //Assert
            Assert.Equal(0, macrosCalculator.Weight);
            Assert.Equal(0, macrosCalculator.Height);
            Assert.Equal(0, macrosCalculator.Age);
            Assert.Equal(true, macrosCalculator.Sex);
            Assert.Equal(Lifestyle.LightlyActive, macrosCalculator.Lifestyle);
        }

        [Fact]
        public void MacrosManager_GivenNegativeValuesAreSetDirectly_AttributesGetSetToZero()
        {
            // Arrange

            // Act
            macrosCalculator.Weight = -1;
            macrosCalculator.Height = -1;
            macrosCalculator.Age = -1;
            macrosCalculator.Sex = true;
            macrosCalculator.Lifestyle = Lifestyle.LightlyActive;

            // Assert
            Assert.Equal(0, macrosCalculator.Weight);
            Assert.Equal(0, macrosCalculator.Height);
            Assert.Equal(0, macrosCalculator.Age);
            Assert.Equal(true, macrosCalculator.Sex);
            Assert.Equal(Lifestyle.LightlyActive, macrosCalculator.Lifestyle);
        }

        [Fact]
        public void GetProtein_GivenValidData_ReturnsValidResult()
        {
            //Arrange
            macrosCalculator.Weight = 100;
            var expected = 80;

            //Act
            var result = macrosCalculator.GetProtein();

            //Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetWater_GivenValidData_ReturnsValidResult()
        {
            //Arrange
            macrosCalculator.Weight = 80;
            var expected = 3484.8;

            //Act
            var result = macrosCalculator.GetWater();

            //Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetTdee_GivenValidDataForMale_ReturnsValidResult()
        {
            //Arrange
            macrosCalculator = new MacrosCalculator(80, 175, 21, true, Lifestyle.LightlyActive);
            var expected = ((13.7516 * 80) + (5.0033 * 175) - (6.755 * 21) + 66.473) * ((double)((int)Lifestyle.LightlyActive) / 1000);

            //Act
            var result = macrosCalculator.GetTdee();

            //Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetTdee_GivenValidDataForFemale_ReturnsValidResult()
        {
            //Arrange
            macrosCalculator = new MacrosCalculator(80, 175, 21, false, Lifestyle.LightlyActive);
            var expected = ((9.5634 * 80) + (1.8496 * 175) - (4.6756 * 21) + 655.0955) * ((double)((int)Lifestyle.LightlyActive) / 1000);

            //Act
            var result = macrosCalculator.GetTdee();

            //Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetCarbs_GivenValidData_ReturnsValidResult()
        {
            //Arrange
            macrosCalculator = new MacrosCalculator(80, 175, 21, false, Lifestyle.LightlyActive);
            var calories = macrosCalculator.GetTdee();
            var expected = (calories * 0.50) / 4;

            //Act
            var result = macrosCalculator.GetCarbs();

            //Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetFat_GivenValidData_ReturnsValidResult()
        {
            //Arrange
            macrosCalculator = new MacrosCalculator(80, 175, 21, false, Lifestyle.LightlyActive);
            var calories = macrosCalculator.GetTdee();
            var expected = (calories * 0.2) / 9;

            //Act
            var result = macrosCalculator.GetFat();

            //Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetFiber_GivenValidData_ReturnsValidResult()
        {
            //Arrange
            macrosCalculator = new MacrosCalculator(80, 175, 21, false, Lifestyle.LightlyActive);
            var calories = macrosCalculator.GetTdee();
            var expected = (calories / 1000) * 14;

            //Act
            var result = macrosCalculator.GetFiber();

            //Assert
            Assert.Equal(expected, result);
        }
    }
}