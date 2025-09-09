using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WeatherDashboard.AvaloniaApp.Models
{
    public class ForecastResponse
    {
        [JsonPropertyName("list")] public List<ForecastItem> List { get; set; } = new();
        [JsonPropertyName("city")] public CityInfo City { get; set; } = new();
    }

    public class CityInfo { [JsonPropertyName("name")] public string Name { get; set; } = string.Empty; }

    public class ForecastItem
    {
        [JsonPropertyName("dt")] public long Dt { get; set; }
        [JsonPropertyName("main")] public MainInfo Main { get; set; } = new();
        [JsonPropertyName("weather")] public WeatherDesc[] Weather { get; set; } = Array.Empty<WeatherDesc>();
        public DateTimeOffset Time => DateTimeOffset.FromUnixTimeSeconds(Dt);
    }

    public class DailyForecast
    {
        public DateTime Date { get; init; }
        public double TempAvg { get; init; }
        public double TempMin { get; init; }
        public double TempMax { get; init; }
        public double HumidityAvg { get; init; }
        public string Summary { get; init; } = string.Empty;

        public static List<DailyForecast> From3Hour(ForecastResponse fr)
        {
            var groups = fr.List.GroupBy(i => i.Time.Date);
            var days = new List<DailyForecast>();
            foreach (var g in groups)
            {
                var temps = g.Select(x => x.Main.Temp).ToList();
                var hums = g.Select(x => x.Main.Humidity).ToList();
                string summary = g
                    .GroupBy(x => (x.Weather.FirstOrDefault()?.Description ?? "").ToLowerInvariant())
                    .OrderByDescending(gg => gg.Count())
                    .FirstOrDefault()?.Key ?? "";

                days.Add(new DailyForecast
                {
                    Date = g.Key,
                    TempAvg = temps.Average(),
                    TempMin = temps.Min(),
                    TempMax = temps.Max(),
                    HumidityAvg = hums.Average(),
                    Summary = summary
                });
            }
            return days.OrderBy(d => d.Date).ToList();
        }
    }
}
