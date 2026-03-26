using WeatherClient.Models;

namespace WeatherClient.Services
{
    public interface IWeatherApiClient
    {
        Task<List<CityWeather>?> GetBelarusWeatherAsync();
        Task<CityWeather?> GetCityWeatherAsync(string cityName);
    }
}
