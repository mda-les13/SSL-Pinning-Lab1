using Newtonsoft.Json;

namespace WeatherClient.Models
{
    public class HourlyForecast
    {
        [JsonProperty("time")]
        public DateTime Time { get; set; }

        [JsonProperty("temperature")]
        public double Temperature { get; set; }

        [JsonProperty("precipitationProbability")]
        public int PrecipitationProbability { get; set; }
    }
}
