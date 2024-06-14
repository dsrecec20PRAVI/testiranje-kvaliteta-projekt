using Xunit;
using BusinessLayer.Services;

namespace MacrosManagerTests.UnitTests.Services
{
    public class SecurityServiceTests
    {
        [Fact]
        public void HashPassword_GivenKnownInput_ReturnsCorrectHash()
        {
            var password = "testPassword";
            var expectedHash = "fd5cb51bafd60f6fdbedde6e62c473da6f247db271633e15919bab78a02ee9eb";

            var result = SecurityService.HashPassword(password);

            Assert.Equal(expectedHash, result);
        }

        [Fact]
        public void HashPassword_ForSameInput_ReturnsConsistentHash()
        {
            var password = "consistentInput";

            var firstHash = SecurityService.HashPassword(password);
            var secondHash = SecurityService.HashPassword(password);

            Assert.Equal(firstHash, secondHash);
        }

        [Fact]
        public void HashPassword_NeverReturnsNull()
        {
            var password = "";

            var result = SecurityService.HashPassword(password);

            Assert.NotNull(result);
        }

        [Fact]
        public void HashPassword_ReturnsDifferentHashes_ForDifferentInputs()
        {
            var passwordOne = "passwordOne";
            var passwordTwo = "passwordTwo";

            var hashOne = SecurityService.HashPassword(passwordOne);
            var hashTwo = SecurityService.HashPassword(passwordTwo);

            Assert.NotEqual(hashOne, hashTwo);
        }
    }
}
