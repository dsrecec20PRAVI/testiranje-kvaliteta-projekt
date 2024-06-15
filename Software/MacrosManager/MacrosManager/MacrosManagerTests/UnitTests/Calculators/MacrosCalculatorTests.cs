using BusinessLayer.Calculators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerUnitTests.UnitTests.Calculators
{
    public class MacrosCalculatorTests
    {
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
            var macrosCalculator = new MacrosCalculator();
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
            var macrosCalculator = new MacrosCalculator();
            var expectedResult = 0;

            //Act
            var result = macrosCalculator.GetCarbs();

            //Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GetTdee_GivenCalculatorHasNoDataAndGetFatIsCalled_ReturnsZero()
        {
            //Arrange
            var macrosCalculator = new MacrosCalculator();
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
            var macrosCalculator = new MacrosCalculator();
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
            var macrosCalculator = new MacrosCalculator();
            var expectedResult = 0;

            //Act
            var result = macrosCalculator.GetWater();

            //Assert
            Assert.Equal(expectedResult, result);
        }
    }
}