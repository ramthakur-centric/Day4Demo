using Xunit;
using SmellyDotNetApi.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace SmellyDotNetApi.Tests
{
    public class AuthControllerTests
    {
        [Theory]
        [InlineData("admin", "password123", true)] // Correct credentials
        [InlineData("admin", "wrongpassword", false)] // Wrong password
        [InlineData("wronguser", "password123", false)] // Wrong username
        [InlineData("", "password123", null)] // Empty username
        [InlineData("admin", "", null)] // Empty password
        [InlineData(null, "password123", null)] // Null username
        [InlineData("admin", null, null)] // Null password
        public void Login_ReturnsExpectedResult(string username, string password, bool? expectedSuccess)
        {
            var controller = new AuthController();
            var request = new AuthController.LoginRequest { Username = username, Password = password };
            var result = controller.Login(request);
            if (expectedSuccess == null)
            {
                var badRequest = result as BadRequestObjectResult;
                Assert.NotNull(badRequest);
            }
            else if (expectedSuccess == true)
            {
                var okResult = result as OkObjectResult;
                Assert.NotNull(okResult);
                var value = okResult.Value;
                var valueType = value.GetType();
                var successProp = valueType.GetProperty("success");
                Assert.NotNull(successProp);
                bool success = (bool)successProp.GetValue(value);
                Assert.True(success);
            }
            else
            {
                var unauthorized = result as UnauthorizedObjectResult;
                Assert.NotNull(unauthorized);
                var value = unauthorized.Value;
                var valueType = value.GetType();
                var successProp = valueType.GetProperty("success");
                Assert.NotNull(successProp);
                bool success = (bool)successProp.GetValue(value);
                Assert.False(success);
            }
        }
    }
}
