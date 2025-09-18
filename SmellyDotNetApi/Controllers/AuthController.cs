using Microsoft.AspNetCore.Mvc;

namespace SmellyDotNetApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        public class LoginRequest
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Secure authentication logic (demo)
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Username and password are required.");

            // Simulated user store (replace with DB/Identity in production)
            var storedUsername = "admin";
            var storedPasswordHash = ComputeSha256Hash("password123"); // Simulated hash

            // Simulate user lookup
            if (request.Username == storedUsername && ComputeSha256Hash(request.Password) == storedPasswordHash)
            {
                // Simulate JWT token (replace with real JWT in production)
                var token = "dummy-jwt-token";
                return Ok(new { success = true, message = "Login successful", token });
            }
            else
            {
                return Unauthorized(new { success = false, message = "Invalid credentials" });
            }
        }

        // Helper method for SHA256 hashing
        private static string ComputeSha256Hash(string rawData)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(rawData));
                return BitConverter.ToString(bytes).Replace("-", string.Empty);
            }
        }
        
    }
}
