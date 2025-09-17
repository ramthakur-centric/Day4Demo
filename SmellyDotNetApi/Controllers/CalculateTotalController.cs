using Microsoft.AspNetCore.Mvc;

namespace SmellyDotNetApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CalculateTotalController : ControllerBase
    {
        [HttpPost]
        public IActionResult CalculateTotal([FromBody] int[] numbers)
        {
            // Validate input
            if (numbers == null || numbers.Length == 0)
                return BadRequest("Input array is empty.");

            // Efficient total calculation
            int total = numbers.Sum();

            // Efficient junk data creation (if needed)
            var junk = new string('x', 10000);

            return Ok(new { total, junkLength = junk.Length });
        }
    }
}
