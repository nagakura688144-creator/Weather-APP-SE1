# Weather Dashboard (Avalonia – mac/Win/Linux)

Run on mac + Cursor:

```bash
dotnet restore
export OWM_API_KEY=YOUR_KEY   # or put it in appsettings.json
dotnet run
```


Weather Dashboard (C# / Avalonia)

A cross‑platform desktop app that fetches real-time weather from OpenWeatherMap, shows current conditions and a multi‑day trend chart, and logs every search to CSV. Built as the C# conversion of my Programming 2 final API project (originally Python).

✨ Features

Search by city name or ZIP (e.g., 67226 or 10115,DE)

Current: temp / humidity / wind

Forecast: aggregates 5‑day 3‑hour data into per‑day stats (avg/min/max temp, avg humidity)

Temperature trend plot (ScottPlot)

Search history written to data/history.csv

🧰 Tech

C# .NET (Avalonia UI + ScottPlot)

Config via appsettings.json (or OWM_API_KEY env var)

Cross‑platform (macOS/Windows/Linux)