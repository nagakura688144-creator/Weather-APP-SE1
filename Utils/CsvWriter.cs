using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace WeatherDashboard.AvaloniaApp.Utils
{
    public static class CsvWriter
    {
        private static readonly string HistoryPath = Path.Combine(Settings.DataDir, "history.csv");

        public static void AppendSearch(string city, double temp, double humidity)
        {
            bool newFile = !File.Exists(HistoryPath);
            using var sw = new StreamWriter(HistoryPath, append: true, Encoding.UTF8);
            if (newFile) sw.WriteLine("timestamp,city,temp,humidity");
            sw.WriteLine(string.Join(',' ,
                DateTimeOffset.Now.ToString("o", CultureInfo.InvariantCulture),
                Quote(city),
                temp.ToString(CultureInfo.InvariantCulture),
                humidity.ToString(CultureInfo.InvariantCulture)));
        }

        private static string Quote(string s) => "\"" + s.Replace("\"", "\"\"") + "\"";
        public static string PathToHistory => HistoryPath;
    }
}
