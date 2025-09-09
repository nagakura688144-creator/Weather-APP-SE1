using Avalonia;
using System;
using System.IO;

namespace WeatherDashboard.AvaloniaApp
{
    internal class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "data"));
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .LogToTrace();
    }
}
