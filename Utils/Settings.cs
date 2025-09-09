using System;
using System.IO;
using System.Text.Json;

namespace WeatherDashboard.AvaloniaApp.Utils
{
    public record OwmSettings(string ApiKey, string Units, string Language);

    public static class Settings
    {
        public static OwmSettings LoadOwm()
        {
            string? envKey = Environment.GetEnvironmentVariable("OWM_API_KEY");
            if (!string.IsNullOrWhiteSpace(envKey))
                return new OwmSettings(envKey, "metric", "en");

            var jsonPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using var fs = File.OpenRead(jsonPath);
            using var doc = JsonDocument.Parse(fs);
            var root = doc.RootElement.GetProperty("OpenWeatherMap");
            string key = root.GetProperty("ApiKey").GetString() ?? string.Empty;
            string units = root.TryGetProperty("Units", out var u) ? (u.GetString() ?? "metric") : "metric";
            string lang = root.TryGetProperty("Language", out var l) ? (l.GetString() ?? "en") : "en";
            return new OwmSettings(key, units, lang);
        }

        public static string DataDir => Path.Combine(AppContext.BaseDirectory, "data");
    }
}
