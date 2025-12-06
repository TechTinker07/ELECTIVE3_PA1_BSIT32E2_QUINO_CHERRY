using Microsoft.AspNetCore.Mvc;
using WebApplication5.Models;

namespace WebApplication5.Controllers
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
        public IActionResult GetHello([FromQuery] string name) 
        {
            return Ok(new { greeting = $"Welcomeee {name}" });
        }

        [HttpPost("hello")]
        public IActionResult PostHello([FromBody] CreateStudentRequest dto)
        {
            return Ok(new CreateStudentResponse { Data = $"{dto.FirstName} {dto.LastName} - {dto.Course}" });
        }

        [HttpPut("hello/{id}")]
        public IActionResult UpdateHello(int id, [FromBody] UpdateStudentRequest dto)
        {
            return Ok(new UpdateStudentResponse
            {
                Data = $"Updated student {id}: {dto.FirstName} {dto.LastName} - {dto.Course}"
            });
        }


        [HttpDelete("hello")]
        public IActionResult DeleteHello([FromBody] DeleteStudentRequest dto)
        {
            return Ok(new { message = $"Deleted student {dto.Id}" });
        }




    }
}