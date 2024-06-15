using BusinessLayer.Generators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerUnitTests.UnitTests
{
    public class PasswordGeneratorTests
    {
        [Fact]
        public void Password_ShouldNotBeNullOrWhiteSpace()
        {
            var password = PasswordGenerator.Generate();
            Assert.False(string.IsNullOrWhiteSpace(password));
        }
        [Fact]
        public void Password_ShouldContainAtLeastOneDigit()
        {
            var password = PasswordGenerator.Generate();
            Assert.True(password.Any(char.IsDigit));
        }
        [Fact]
        public void Password_ShouldContainAtLeastOneLetter()
        {
            var password = PasswordGenerator.Generate();
            Assert.True(password.Any(char.IsLetter));
        }
        [Fact]
        public void Password_ShouldBeAtLeast8CharactersLong()
        {
            var password = PasswordGenerator.Generate();
            Assert.True(password.Length >= 8);
        }
        [Fact]
        public void Password_ShouldBeValid()
        {
            var password = PasswordGenerator.Generate();
            Assert.True(IsValidPassword(password));
        }
        private static bool IsValidPassword(string password)
        {
            return !string.IsNullOrWhiteSpace(password)
                && password.Length >= 8
                && password.Any(char.IsLetter)
                && password.Any(char.IsDigit);
        }
    }
}
