# TeeChart NET for Avalonia 
## Versatile native .NET Charting, Map and Gauge control

The TeeChart NET Avalonia Edition is a Nuget based Charting control designed to offer instant chart, map and gauge capabilities to your Avalonia application. With dozens of chart types, statistical functions and developer tools, TeeChart is simply one of the most comprehensive charting libraries available for developers today. Easy to use with designtime editor and an intuitive programming structure we hope you enjoy working with it. 
<br>
For more information visit [https://steema.com/product/net_avalonia](https://steema.com/product/net_avalonia)

<br>

![screenshot](https://www.steema.com/uploads/products/composite.png "Chart Component for Avalonia")

### Nuget package
[Nuget: https://www.nuget.org/packages/Steema.TeeChart.NET.Avalonia](https://www.nuget.org/packages/Steema.TeeChart.NET.Avalonia)

### Requirements

The examples in this repository use **Avalonia 12**:

- Avalonia 12.2.1 (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`)
- Steema.TeeChart.NET.Avalonia 6.2026.11.11
- .NET 8 or later. The examples target .NET 10, except AvaloniaMeteo, which targets .NET 8.

### Examples

| Folder | Description |
|---|---|
| [Avalonia/AvaloniaTest](Avalonia/AvaloniaTest) | Bar, ColorGrid, Surface and Candle series on tabbed pages |
| [Avalonia/AvaloniaMeteo](Avalonia/AvaloniaMeteo) | Weather forecast app using the WeatherAPI.com service |
| [Avalonia/RealtimeDash](Avalonia/RealtimeDash) | Real-time dashboard with charts and gauges |
| [Avalonia/SurfaceSeries](Avalonia/SurfaceSeries) | Surface series created in code (MVVM with ReactiveUI) |
| [Avalonia/TeeChart.Xaml.Avalonia Demo](Avalonia/TeeChart.Xaml.Avalonia%20Demo) | Charts defined in XAML with TeeChart.Xaml.Avalonia, including data binding |

### Upgrading your project from Avalonia 11 to Avalonia 12

These changes were needed to move the examples from Avalonia 11 to Avalonia 12:

- **Packages:** update the Avalonia packages to 12.x and Steema.TeeChart.NET.Avalonia to the latest version.
- **Developer Tools:** `Avalonia.Diagnostics` is not available for Avalonia 12. Use `AvaloniaUI.DiagnosticsSupport` and call `this.AttachDeveloperTools()` from `App.Initialize()`, not from the window.
- **CheckBox events:** `Checked` and `Unchecked` were removed. Use `IsCheckedChanged`.
- **Compiled bindings** are on by default. Add `x:DataType` to your views, or set `<AvaloniaUseCompiledBindingsByDefault>false</AvaloniaUseCompiledBindingsByDefault>` in the project file to keep reflection bindings.
- **ReactiveUI:** replace `Avalonia.ReactiveUI` with `ReactiveUI.Avalonia`, change `using Avalonia.ReactiveUI;` to `using ReactiveUI.Avalonia;`, and pass a builder callback: `.UseReactiveUI(_ => { })`.
- **Other packages:** use their Avalonia 12 versions, for example `Avalonia.AvaloniaEdit` 12.0.0 and `MessageBox.Avalonia` 12.1.0.

### Useful pages
 
- [License installation 'how-to' Guide](https://www.steema.com/docs/teechart/introdocs/teeavalonia.html)
 
- [Documentation & API Reference](http://www.teechart.net/docs/TeeChartNET/)

- [License](https://www.steema.com/licensing/net_avalonia)

### Other Examples:

- [Examples, Steema on Github](https://github.com/Steema),
  [Examples WinForms](https://github.com/Steema/TeeChart-for-.NET-CSharp-WinForms-samples),
  [Examples WPF](https://github.com/Steema/TeeChart-for-.NET-CSharp-WPF-samples)


<br>
Other companion products that can use common source code to extend your projects:

#### TeeChart .NET for Blazor:
- [Nuget: https://www.nuget.org/packages/Steema.TeeChart.NET.Blazor/](https://www.nuget.org/packages/Steema.TeeChart.NET.Blazor)
- [Examples on github](https://github.com/Steema/TeeChart-NET-Pro-Samples/tree/main/Blazor)

#### TeeChart for .NET MAUI:
- [Nuget: https://www.nuget.org/packages/Steema.TeeChart.NET.MAUI/](https://www.nuget.org/packages/Steema.TeeChart.NET.MAUI)
- [Examples on github](https://github.com/Steema/TeeChart-NET-Pro-Samples/tree/main/MAUI)

#### TeeChart for Xamarin.Forms:
- [Nuget: https://www.nuget.org/packages/Steema.TeeChart.NET.Xamarin.Forms/](https://www.nuget.org/packages/Steema.TeeChart.NET.Xamarin.Forms)
- [Examples on github](https://github.com/Steema/TeeChart-NET-Pro-Samples/tree/main/Xamarin)


### Support and Feedback

If you want to ask questions, report a bug or submit a feature request, visit Steema Support page: [https://www.steema.com/support_options](https://www.steema.com/support_options)

### About Steema

Founded in 1996 and based in Girona, Catalonia (Spain). Steema Software SL is dedicated to the development of software component libraries for developers, chiefly charting/data-visualisation products.
Steema’s component libraries are used by more than 22.000 organizations across 140 countries in a variety of many conventional and non-conventional sectors, including scientific, financial, business, industrial, sport & marketing.
Software applications and services that use Steema’s components include desktop, server, web and mobile applications.<br>
[https://www.steema.com/](https://www.steema.com/) - info@steema.com



