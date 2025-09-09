using System.Text.Json.Serialization;

namespace WeatherDashboard.AvaloniaApp.Models
{
    public class CurrentWeather
    {
        [JsonPropertyName("weather")] public WeatherDesc[] Weather { get; set; } = new WeatherDesc[0];
        [JsonPropertyName("main")] public MainInfo Main { get; set; } = new MainInfo();
        [JsonPropertyName("wind")] public WindInfo Wind { get; set; } = new WindInfo();
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    }

    public class WeatherDesc { [JsonPropertyName("description")] public string Description { get; set; } = string.Empty; }
    public class MainInfo
    {
        [JsonPropertyName("temp")] public double Temp { get; set; }
        [JsonPropertyName("humidity")] public double Humidity { get; set; }
    }
    public class WindInfo { [JsonPropertyName("speed")] public double Speed { get; set; } }
}
