using Newtonsoft.Json;

namespace WeatherClient.Models
{
    public class CityWeather
    {
        [JsonProperty("cityName")]
        public string CityName { get; set; } = "";

        [JsonProperty("latitude")]
        public double Latitude { get; set; }

        [JsonProperty("longitude")]
        public double Longitude { get; set; }

        [JsonProperty("temperature")]
        public double Temperature { get; set; }

        [JsonProperty("humidity")]
        public int Humidity { get; set; }

        [JsonProperty("windSpeed")]
        public double WindSpeed { get; set; }

        [JsonProperty("precipitation")]
        public double Precipitation { get; set; }

        [JsonProperty("weatherCode")]
        public int WeatherCode { get; set; }

        [JsonProperty("timestamp")]
        public DateTime Timestamp { get; set; }

        [JsonProperty("hourlyForecast")]
        public List<HourlyForecast> HourlyForecast { get; set; } = new();

        [JsonIgnore]
        public string WeatherDescription => GetWeatherDescription(WeatherCode);

        [JsonIgnore]
        public string TemperatureIcon => Temperature switch
        {
            < -10 => "🥶",
            < 0 => "❄️",
            < 10 => "🌡️",
            < 20 => "☀️",
            < 30 => "🔥",
            _ => "🥵"
        };

        private string GetWeatherDescription(int code) => code switch
        {
            0 => "Ясно ☀️",
            1 or 2 or 3 => "Облачно ☁️",
            45 or 48 => "Туман 🌫️",
            51 or 53 or 55 => "Морось 💧",
            61 or 63 or 65 => "Дождь 🌧️",
            71 or 73 or 75 => "Снег ❄️",
            80 or 81 or 82 => "Ливень ⛈️",
            95 or 96 or 99 => "Гроза ⚡",
            _ => "Неизвестно ❓"
        };
    }
}
