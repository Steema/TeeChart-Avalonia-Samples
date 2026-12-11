# TeeChart for Avalonia Weather Forecast Demo

### Requirements

- .NET 8 SDK or later (the project targets .NET 8)
- Avalonia 12.2.1
- Steema.TeeChart.NET.Avalonia 6.2026.11.11
- MessageBox.Avalonia 12.1.0

### Running the demo

From the `AvaloniaMeteo` folder:

```
dotnet run
```

### WeatherAPI
The demo uses the WeatherAPI.com API: https://www.weatherapi.com

Note the use of the API_Key in the Controllers\WeatherController.cs file, that provides a 3 day forecast: 
#### private const string API_KEY = "f55e1b187df24acd8d4104955251107";

It can be replaced by your own key that you can obtain at no-charge from WeatherAPI, giving a 10 day forecast during a trial period.