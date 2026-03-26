using System.Net.Http;
using Microsoft.Extensions.Logging;
using WeatherClient.Models;
using System.Net.Http.Json;

namespace WeatherClient.Services
{
    public class WeatherApiClient : IWeatherApiClient
    {
        private readonly HttpClient _httpClient;

        public WeatherApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<CityWeather>?> GetBelarusWeatherAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/weather/belarus");

                if (response.IsSuccessStatusCode)
                {
                    var weather = await response.Content.ReadFromJsonAsync<List<CityWeather>>();
                    return weather;
                }
                else
                {
                    return null;
                }
            }
            catch (HttpRequestException ex)
            {
                throw;
            }
        }

        public async Task<CityWeather?> GetCityWeatherAsync(string cityName)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/weather/{cityName}");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<CityWeather>();
                }
                return null;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
