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
    }
}
