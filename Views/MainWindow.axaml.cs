using Avalonia.Controls;
using Avalonia.Input;
using ScottPlot;
using ScottPlot.Avalonia;
using ScottPlot.TickGenerators;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WeatherDashboard.AvaloniaApp.Models;
using WeatherDashboard.AvaloniaApp.Services;
using WeatherDashboard.AvaloniaApp.Utils;

namespace WeatherDashboard.AvaloniaApp.Views
{
    public partial class MainWindow : Window
    {
        private readonly WeatherService _svc = new();
        private readonly ObservableCollection<string> _recent = new();

        public MainWindow()
        {
            InitializeComponent();
            SearchBtn.Click += async (_, __) => await SearchAsync(CityBox.Text ?? string.Empty);
            CityBox.KeyDown += async (_, e) => { if (e.Key == Key.Enter) await SearchAsync(CityBox.Text ?? string.Empty); };
            RecentCombo.SelectionChanged += async (_, __) => {
                if (RecentCombo.SelectedItem is string city) await SearchAsync(city);
            };
            // Bind once
            RecentCombo.ItemsSource = _recent;
            LoadRecentFromHistory();
        }

        private void LoadRecentFromHistory()
        {
            try
            {
                if (File.Exists(CsvWriter.PathToHistory))
                {
                    var cities = File.ReadAllLines(CsvWriter.PathToHistory)
                        .Skip(1)
                        .Select(line => SafeSplit(line))
                        .Where(parts => parts.Length >= 2)
                        .Select(parts => parts[1].Trim('"'))
                        .Reverse()
                        .Distinct()
                        .Take(10)
                        .ToList();
                    _recent.Clear();
                    foreach (var c in cities) _recent.Add(c);
                }
            }
            catch { }
        }

        private static string[] SafeSplit(string line)
        {
            var parts = new List<string>();
            bool inQuotes = false; var current = string.Empty;
            foreach (char c in line)
            {
                if (c == '"') { inQuotes = !inQuotes; current += c; }
                else if (c == ',' && !inQuotes) { parts.Add(current); current = string.Empty; }
                else current += c;
            }
            parts.Add(current);
            return parts.ToArray();
        }

        private async Task SearchAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city)) return;
            try
            {
                IsEnabled = false;
                var result = await _svc.GetCityWeatherAsync(city);
                if (result == null)
                {
                    await MessageBox.Show(this, "City not found.", "Not Found");
                    return;
                }
                var (current, days) = result.Value;
                UpdateNow(current);
                UpdatePlot(days);
                ForecastGrid.ItemsSource = days;

                CsvWriter.AppendSearch(current.Name, current.Main.Temp, current.Main.Humidity);
                if (!_recent.Contains(current.Name))
                    _recent.Insert(0, current.Name);
            }
            catch (Exception ex)
            {
                await MessageBox.Show(this, ex.Message, "Error");
            }
            finally
            {
                IsEnabled = true;
            }
        }

        private void UpdateNow(CurrentWeather cw)
        {
            NowText.Text = $"{cw.Name}: {cw.Main.Temp:F1}°, {cw.Weather.FirstOrDefault()?.Description ?? string.Empty}";
            DetailsText.Text = $"Humidity {cw.Main.Humidity:F0}% | Wind {cw.Wind.Speed:F1} m/s";
        }

        private void UpdatePlot(List<DailyForecast> days)
        {
            Plot1.Plot.Clear();
            double[] xs = days.Select(d => d.Date.ToOADate()).ToArray();
            double[] ys = days.Select(d => d.TempAvg).ToArray();
            Plot1.Plot.Add.Scatter(xs, ys);
            Plot1.Plot.Axes.Bottom.TickGenerator = new DateTimeAutomatic();
            Plot1.Plot.Title("Avg Temp (Next Days)");
            Plot1.Plot.YLabel("Temp");
            Plot1.Refresh();
        }
    }

    public static class MessageBox
    {
        public static async Task Show(Window owner, string message, string title)
        {
            var dialog = new Window
            {
                Title = title,
                Width = 400,
                Height = 160,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel { Margin = new Avalonia.Thickness(16), Children =
                {
                    new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                    new Button { Content = "OK", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right, Margin = new Avalonia.Thickness(0,12,0,0) }
                }}
            };

            var okBtn = ((dialog.Content as StackPanel)!.Children[1] as Button)!;
            okBtn.Click += (_, __) => dialog.Close();
            await dialog.ShowDialog(owner);
        }
    }
}
