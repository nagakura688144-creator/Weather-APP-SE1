using System.Text.Json.Serialization;

namespace WeatherDashboard.AvaloniaApp.Models
{
    public class GeoResult
    {
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
        [JsonPropertyName("lat")] public double Lat { get; set; }
        [JsonPropertyName("lon")] public double Lon { get; set; }
        [JsonPropertyName("country")] public string Country { get; set; } = string.Empty;
        [JsonPropertyName("state")] public string? State { get; set; }
        public override string ToString() => string.IsNullOrWhiteSpace(State) ? $"{Name}, {Country}" : $"{Name}, {State}, {Country}";
    }
}
