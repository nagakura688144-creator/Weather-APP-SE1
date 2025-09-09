using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherDashboard.AvaloniaApp.Models;
using WeatherDashboard.AvaloniaApp.Utils;
using System.Net;                  // HttpStatusCode 用
using System.Text.RegularExpressions; // ZIP 判定用


namespace WeatherDashboard.AvaloniaApp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _http;
        private readonly OwmSettings _settings;

        public WeatherService(HttpClient? http = null)
        {
            _http = http ?? new HttpClient();
            _settings = Settings.LoadOwm();
            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
                throw new InvalidOperationException("OpenWeatherMap API key is missing. Set OWM_API_KEY or appsettings.json.");
        }

        public async Task<GeoResult?> GetCoordinatesAsync(string query)
        {
            var q = (query ?? "").Trim();

    // A) US ZIP（12345 または 12345-6789）なら zip API
            if (Regex.IsMatch(q, @"^\d{5}(-\d{4})?$"))
            return await GetCoordinatesByZipAsync(q, "US");

    // B) 「郵便番号,国コード」形式（例: 10115,DE / 75008,FR / 110001,IN）
            var m = Regex.Match(q, @"^(?<zip>\d{3,10})\s*,\s*(?<cc>[A-Za-z]{2})$");
            if (m.Success)
                return await GetCoordinatesByZipAsync(m.Groups["zip"].Value, m.Groups["cc"].Value.ToUpperInvariant());

    // C) それ以外は都市名検索（従来どおり）
            var url = $"https://api.openweathermap.org/geo/1.0/direct?q={Uri.EscapeDataString(q)}&limit=1&appid={_settings.ApiKey}";
            using var resp = await _http.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            var stream = await resp.Content.ReadAsStreamAsync();
            var results = await JsonSerializer.DeserializeAsync<List<GeoResult>>(stream);
            return (results != null && results.Count > 0) ? results[0] : null;
        }

        private async Task<GeoResult?> GetCoordinatesByZipAsync(string zip, string country)
{
    var url = $"https://api.openweathermap.org/geo/1.0/zip?zip={Uri.EscapeDataString(zip)},{Uri.EscapeDataString(country)}&appid={_settings.ApiKey}";
    using var resp = await _http.GetAsync(url);

    // 不正なZIPだと 404 が返る
    if (resp.StatusCode == HttpStatusCode.NotFound)
        return null;

    resp.EnsureSuccessStatusCode();

    using var stream = await resp.Content.ReadAsStreamAsync();
    using var doc = await JsonDocument.ParseAsync(stream);
    var root = doc.RootElement;

    return new GeoResult
    {
        Name = root.TryGetProperty("name", out var n) ? (n.GetString() ?? zip) : zip,
        Lat = root.GetProperty("lat").GetDouble(),
        Lon = root.GetProperty("lon").GetDouble(),
        Country = root.TryGetProperty("country", out var c) ? (c.GetString() ?? country) : country,
        State = null
    };
}


        


        public async Task<CurrentWeather> GetCurrentByCoordsAsync(double lat, double lon)
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&units={_settings.Units}&lang={_settings.Language}&appid={_settings.ApiKey}";
            using var resp = await _http.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            var stream = await resp.Content.ReadAsStreamAsync();
            var cw = await JsonSerializer.DeserializeAsync<CurrentWeather>(stream);
            return cw ?? new CurrentWeather();
        }

        public async Task<ForecastResponse> GetForecastByCoordsAsync(double lat, double lon)
        {
            var url = $"https://api.openweathermap.org/data/2.5/forecast?lat={lat}&lon={lon}&units={_settings.Units}&lang={_settings.Language}&appid={_settings.ApiKey}";
            using var resp = await _http.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            var stream = await resp.Content.ReadAsStreamAsync();
            var fr = await JsonSerializer.DeserializeAsync<ForecastResponse>(stream);
            return fr ?? new ForecastResponse();
        }

        public async Task<(CurrentWeather Current, System.Collections.Generic.List<DailyForecast> Days)?> GetCityWeatherAsync(string city)
        {
            var geo = await GetCoordinatesAsync(city);
            if (geo == null) return null;

            var current = await GetCurrentByCoordsAsync(geo.Lat, geo.Lon);
            var forecast = await GetForecastByCoordsAsync(geo.Lat, geo.Lon);
            var days = DailyForecast.From3Hour(forecast);
            return (current, days);
        }
    }
}
