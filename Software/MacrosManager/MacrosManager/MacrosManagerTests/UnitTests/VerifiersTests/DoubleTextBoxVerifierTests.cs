using OpenTK.Input;
using PresentationLayerWPF.Verifiers;
using System;
using System.Windows.Input;
using Windows.UI.Core;
using Windows.UI.Xaml.Controls;
using Xunit;

namespace MacrosManagerTests.UnitTests.VerifiersTests
{
    public class DoubleTextBoxVerifierTests
    {
        [Theory]
        [InlineData("123.4", true)]
        [InlineData("0.1", true)]
        [InlineData(".1", true)]
        [InlineData("123.", true)]
        [InlineData("123", true)]
        [InlineData("0", true)]
        [InlineData("0.0", true)]
        [InlineData("123.45", false)]
        [InlineData("abc", false)]
        [InlineData("123.a", false)]
        public void IsValidDoubleWithOneDecimal_VariousInputs_ReturnsExpectedResult(string input, bool expected)
        {
            // Act
            bool result = DoubleTextBoxVerifier.IsValidDoubleWithOneDecimal(input);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
