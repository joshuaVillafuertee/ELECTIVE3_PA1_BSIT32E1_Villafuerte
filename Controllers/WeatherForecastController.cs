using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("hello")]
        public IActionResult Hello() => Ok("hello");

        [HttpGet("student")]
        public IActionResult Student() => Ok(new
        {
            firstname = "Joshua Andrei",
            middlename = "Fortuna",
            lastname = "Villafuerte",
            course = "BSIT"
        });

        [HttpPost("hello")]
        public IActionResult HelloPost([FromBody] HelloPostRequest request)
        {
            var response = new HelloResponse
            {
                Message = $"Hello {request.Name}, hello!"
            };

            return Ok(response);
        }

        [HttpPut("hello")]
        public IActionResult HelloPut([FromBody] HelloPutRequest request)
        {
            var response = new HelloResponse
            {
                Message = $"Updated: {request.Name} said {request.Greetings}"
            };

            return Ok(response);
        }

        [HttpDelete("hello")]
        public IActionResult HelloDelete([FromBody] HelloDelete request)
        {
            var response = new HelloResponse
            {
                Message = $"Deleted hello for {request.Name}"
            };

            return Ok(response);
        }

        [HttpDelete("hello/{name}")]
        public IActionResult HelloDeleteByName(string name)
        {
            var response = new HelloResponse
            {
                Message = $"Deleted hello for {name}"
            };

            return Ok(response);
        }
    }
}
