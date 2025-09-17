using Xunit;
using SmellyDotNetApi.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace SmellyDotNetApi.Tests
{
    public class CalculateTotalControllerTests
    {
        [Fact]
        public void CalculateTotal_ReturnsCorrectTotalAndJunkLength()
        {
            // Arrange
            var controller = new CalculateTotalController();
            int[] numbers = { 1, 2, 3, 4, 5 };

            // Act
            var result = controller.CalculateTotal(numbers) as OkObjectResult;

            // Assert
            Assert.NotNull(result);
            var value = result.Value;
            var valueType = value.GetType();
            var totalProp = valueType.GetProperty("total");
            var junkLengthProp = valueType.GetProperty("junkLength");
            Assert.NotNull(totalProp);
            Assert.NotNull(junkLengthProp);
            int total = (int)totalProp.GetValue(value);
            int junkLength = (int)junkLengthProp.GetValue(value);
            Assert.Equal(15, total); // 1+2+3+4+5
            Assert.Equal(10000, junkLength);
        }

        [Fact]
        public void CalculateTotal_EmptyArray_ReturnsBadRequest()
        {
            var controller = new CalculateTotalController();
            int[] numbers = { };
            var result = controller.CalculateTotal(numbers) as BadRequestObjectResult;
            Assert.NotNull(result);
            Assert.Equal("Input array is empty.", result.Value);
        }
    }
}
