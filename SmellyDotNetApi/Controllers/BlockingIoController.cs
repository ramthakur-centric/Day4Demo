using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;

namespace SmellyDotNetApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BlockingIoController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            // Simulate async IO (good practice)
            await Task.Delay(5000); // Non-blocking delay for 5 seconds
            var data = await System.IO.File.ReadAllTextAsync("appsettings.json"); // Async file read
            return Ok(new { message = "Async IO completed", length = data.Length });
        }
       
    }
}
