using System.Text.Json;
using WeatherServer.Models;

namespace WeatherServer.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<WeatherService> _logger;

        private static readonly Dictionary<string, (double Lat, double Lon)> BelarusCities = new()
    {
        { "Минск", (53.9006, 27.5590) },
        { "Гомель", (52.4345, 30.9754) },
        { "Гродно", (53.6884, 23.8258) },
        { "Брест", (52.0976, 23.7340) },
        { "Витебск", (55.1904, 30.2049) },
        { "Могилёв", (53.9168, 30.3449) },
        { "Бобруйск", (53.1384, 29.2214) },
        { "Барановичи", (53.1327, 26.0139) },
        { "Орша", (54.5081, 30.4172) },
        { "Лида", (53.8833, 25.3000) }
    };

        public WeatherService(ILogger<WeatherService> logger)
        {
            _logger = logger;
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://api.open-meteo.com/v1/"),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        public async Task<List<CityWeather>> GetWeatherForBelarusCities()
        {
            var results = new List<CityWeather>();

            foreach (var city in BelarusCities)
            {
                try
                {
                    var weather = await FetchWeatherData(city.Key, city.Value.Lat, city.Value.Lon);
                    if (weather != null)
                        results.Add(weather);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Не удалось получить данные для города {City}", city.Key);
                }
            }

            return results;
        }

        public async Task<CityWeather?> GetWeatherForCity(string cityName)
        {
            if (!BelarusCities.TryGetValue(cityName, out var coords))
                return null;

            return await FetchWeatherData(cityName, coords.Lat, coords.Lon);
        }

        private async Task<CityWeather?> FetchWeatherData(string cityName, double lat, double lon)
        {
            var url = $"forecast?latitude={lat.ToString().Replace(',', '.')}&longitude={lon.ToString().Replace(',', '.')}" +
                      $"&current=temperature_2m,relative_humidity_2m,wind_speed_10m,precipitation,weather_code" +
                      $"&hourly=temperature_2m,precipitation_probability" +
                      $"&timezone=auto";

            var response = await _httpClient.GetStringAsync(url);
            var jsonData = JsonDocument.Parse(response);

            var current = jsonData.RootElement.GetProperty("current");
            var hourly = jsonData.RootElement.GetProperty("hourly");

            var weather = new CityWeather
            {
                CityName = cityName,
                Latitude = lat,
                Longitude = lon,
                Temperature = current.GetProperty("temperature_2m").GetDouble(),
                Humidity = current.GetProperty("relative_humidity_2m").GetInt32(),
                WindSpeed = current.GetProperty("wind_speed_10m").GetDouble(),
                Precipitation = current.GetProperty("precipitation").GetDouble(),
                WeatherCode = current.GetProperty("weather_code").GetInt32(),
                Timestamp = DateTime.Parse(current.GetProperty("time").GetString()!),
                HourlyForecast = ExtractHourlyForecast(hourly)
            };

            return weather;
        }

        private List<HourlyForecast> ExtractHourlyForecast(JsonElement hourly)
        {
            var times = hourly.GetProperty("time").EnumerateArray().Select(t => t.GetString()!).Take(24).ToList();
            var temps = hourly.GetProperty("temperature_2m").EnumerateArray().Select(t => t.GetDouble()).Take(24).ToList();
            var precip = hourly.GetProperty("precipitation_probability").EnumerateArray().Select(p => p.GetInt32()).Take(24).ToList();

            var forecast = new List<HourlyForecast>();
            for (int i = 0; i < Math.Min(times.Count, temps.Count); i++)
            {
                forecast.Add(new HourlyForecast
                {
                    Time = DateTime.Parse(times[i]),
                    Temperature = temps[i],
                    PrecipitationProbability = precip[i]
                });
            }

            return forecast;
        }
    }
}
