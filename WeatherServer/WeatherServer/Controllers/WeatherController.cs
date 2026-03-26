using Microsoft.AspNetCore.Mvc;
using WeatherServer.Services;

namespace WeatherServer.Controllers
{
    [ApiController]
    [Route("api")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }


        [HttpGet("weather/belarus")]
        public async Task<IActionResult> GetBelarusWeather()
        {
            try
            {
                var weatherData = await _weatherService.GetWeatherForBelarusCities();
                return Ok(weatherData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Не удалось получить данные о погоде" });
            }
        }

        [HttpGet("weather/{cityName}")]
        public async Task<IActionResult> GetCityWeather(string cityName)
        {
            try
            {
                var weatherData = await _weatherService.GetWeatherForCity(cityName);
                if (weatherData == null)
                    return NotFound(new { error = $"Город {cityName} не найден" });

                return Ok(weatherData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Не удалось получить данные о погоде" });
            }
        }

        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
        }
    }
}
