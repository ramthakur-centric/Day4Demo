using Xunit;
using SmellyDotNetApi.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace SmellyDotNetApi.Tests
{
    public class BlockingIoControllerTests
    {
        [Fact]
        public async Task Get_ReturnsOkResultWithMessageAsync()
        {
            var controller = new BlockingIoController();
            var result = await controller.Get() as OkObjectResult;
            Assert.NotNull(result);
            var value = result.Value;
            var valueType = value.GetType();
            var messageProp = valueType.GetProperty("message");
            var lengthProp = valueType.GetProperty("length");
            Assert.NotNull(messageProp);
            Assert.NotNull(lengthProp);
            var message = messageProp.GetValue(value) as string;
            var length = (int)lengthProp.GetValue(value);
            Assert.Equal("Async IO completed", message);
            Assert.True(length > 0);
        }
    }
}
