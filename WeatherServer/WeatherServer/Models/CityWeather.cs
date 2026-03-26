namespace WeatherServer.Models
{
    public class CityWeather
    {
        public string CityName { get; set; } = "";
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Temperature { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public double Precipitation { get; set; }
        public int WeatherCode { get; set; }
        public DateTime Timestamp { get; set; }
        public List<HourlyForecast> HourlyForecast { get; set; } = new();

        public string WeatherDescription => GetWeatherDescription(WeatherCode);

        private string GetWeatherDescription(int code) => code switch
        {
            0 => "Ясно",
            1 or 2 or 3 => "Облачно",
            45 or 48 => "Туман",
            51 or 53 or 55 => "Морось",
            61 or 63 or 65 => "Дождь",
            71 or 73 or 75 => "Снег",
            80 or 81 or 82 => "Ливень",
            95 or 96 or 99 => "Гроза",
            _ => "Неизвестно"
        };
    }
}
