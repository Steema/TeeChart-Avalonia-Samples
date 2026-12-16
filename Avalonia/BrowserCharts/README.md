# TeeChart for Avalonia Browser Demo

### Minimum Requirements

- .NET 8 SDK or later (the project targets .NET 8)
- Avalonia 12.2.1
- Steema.TeeChart.NET.Avalonia 6.2026.12.14
- MessageBox.Avalonia 12.1.0

### Running the demo

From the `BrowserCharts` folder:

```
dotnet run
```

### Notes

To view the TeeChart render in BrowserCharts.Browser, please note that full performance is only achieved when Published. In debug mode expect "slow" performance.

Note too, that there are two trimmer lines in BrowserTest.Browser.csproj and it is set to publish as an AOT-compiled Release build.