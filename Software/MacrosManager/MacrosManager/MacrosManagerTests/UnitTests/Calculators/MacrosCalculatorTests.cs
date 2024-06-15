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
    }
}
