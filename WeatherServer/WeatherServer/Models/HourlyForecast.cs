namespace WeatherServer.Models
{
    public class HourlyForecast
    {
        public DateTime Time { get; set; }
        public double Temperature { get; set; }
        public int PrecipitationProbability { get; set; }
    }
}
