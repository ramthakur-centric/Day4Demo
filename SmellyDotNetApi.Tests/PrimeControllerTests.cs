using Xunit;
using SmellyDotNetApi.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace SmellyDotNetApi.Tests
{
    public class PrimeControllerTests
    {
        [Theory]
        [InlineData(2, true)]
        [InlineData(3, true)]
        [InlineData(4, false)]
        [InlineData(17, true)]
        [InlineData(20, false)]
        [InlineData(90001, null)] // Should be rejected
        [InlineData(1, null)] // Should be rejected
        [InlineData(0, null)] // Edge: zero
        [InlineData(-5, null)] // Edge: negative number
        [InlineData(89999, false)] // Large valid prime
        [InlineData(90000, false)] // Large valid non-prime
        public void IsPrime_ReturnsExpectedResult(int number, bool? expected)
        {
            var controller = new PrimeController();
            var result = controller.IsPrime(number);
            if (expected == null)
            {
                var badRequest = result as BadRequestObjectResult;
                Assert.NotNull(badRequest);
            }
            else
            {
                var okResult = result as OkObjectResult;
                Assert.NotNull(okResult);
                var value = okResult.Value;
                var valueType = value.GetType();
                var isPrimeProp = valueType.GetProperty("isPrime");
                Assert.NotNull(isPrimeProp);
                bool isPrime = (bool)isPrimeProp.GetValue(value);
                Assert.Equal(expected, isPrime);
            }
        }
    }
}
