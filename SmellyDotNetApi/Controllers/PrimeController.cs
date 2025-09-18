using Microsoft.AspNetCore.Mvc;
using System;

namespace SmellyDotNetApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PrimeController : ControllerBase
    {
        [HttpGet("isprime/{number}")]
        public IActionResult IsPrime(int number)
        {
            // Security: Validate user input
            if (number <= 1)
                return BadRequest("Number must be greater than 1.");
            if (number > 90000)
                return BadRequest("Number must not be greater than 90,000.");
            if (number == 2)
                return Ok(new { number, isPrime = true });
            if (number % 2 == 0)
                return Ok(new { number, isPrime = false });
            for (int i = 3; i <= Math.Sqrt(number); i += 2)
            {
                if (number % i == 0)
                    return Ok(new { number, isPrime = false });
            }
            return Ok(new { number, isPrime = true });
        }
    }
}
