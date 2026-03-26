using WeatherServer.Models;

namespace WeatherServer.Services
{
    public interface IWeatherService
    {
        Task<List<CityWeather>> GetWeatherForBelarusCities();
        Task<CityWeather?> GetWeatherForCity(string cityName);
    }
}
