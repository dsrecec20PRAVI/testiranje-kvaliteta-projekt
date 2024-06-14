using PresentationLayerWPF.Verifiers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests.VerifiersTests
{
    public class RegistrationVerifierTests
    {
        [Theory]
        [InlineData("Marko", true)]
        [InlineData("Crnolatec", true)]
        [InlineData("", false)]
        [InlineData(" ", false)]
        [InlineData("Aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", false)]
        [InlineData("John3", false)]
        public void IsValidName_ReturnsExpectedResult(string input, bool expected)
        {
            bool result = RegistrationVerifier.IsValidName(input);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("email@example.com", true)]
        [InlineData("email@example.foi.hr", true)]
        [InlineData("email@.com", false)]
        [InlineData("email@example", false)]
        [InlineData("email@111.222.333.44444", false)]
        [InlineData("plainaddress", false)]
        [InlineData("@no-local-part.com", false)]
        public void IsValidEmail_ReturnsExpectedResult(string email, bool expected)
        {
            bool result = RegistrationVerifier.IsValidEmail(email);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("Password1", true)]
        [InlineData("pass1", false)]
        [InlineData("password", false)]
        [InlineData("12345678", false)]
        [InlineData(" ", false)]
        [InlineData("", false)]
        public void IsValidPassword_ReturnsExpectedResult(string password, bool expected)
        {
            bool result = RegistrationVerifier.IsValidPassword(password);
            Assert.Equal(expected, result);
        }
    }
}
