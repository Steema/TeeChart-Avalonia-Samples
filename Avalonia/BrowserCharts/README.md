# TeeChart for Avalonia Browser Demo

TeeChart charts in an Avalonia app that runs in the web browser with WebAssembly. The same code also runs as a desktop app.

The demo has three tabs:

- **Surface Series:** a 1000×1000 surface (one million points) drawn by the graphics card (`UseGpu`), with a `LegendPalette` colour strip, point values under the mouse (`MarksTip`) and mouse rotation. **Start live data** changes every value before each repaint and shows the number of repaints per second.
- **Line and Area Series:** a line and a smoothed, transparent area.
- **Sunburst Series:** teams by country and department.

### Requirements

- .NET 11 SDK (the projects target `net11.0` and `net11.0-browser`)
- The `wasm-tools` workload, for the browser build: `dotnet workload install wasm-tools`
- Avalonia 12.2.1
- Steema.TeeChart.NET.Avalonia 6.2026.12.17

### Running the demo

On the desktop, from this folder:

```
dotnet run --project BrowserCharts.Desktop
```

In the browser, publish a Release build from the `BrowserCharts.Browser` folder:

```
dotnet publish -c Release -o publish
```

Then serve the `publish/wwwroot` folder with any static web server and open it in the browser. The first publish takes several minutes because the app is compiled ahead of time (AOT).

`dotnet run --project BrowserCharts.Browser` also works, but a Debug build runs without AOT, so the charts are much slower than in a published build.

### Notes

- The surface uses `UseGpu`, which needs WebGL 2 in the browser or OpenGL on the desktop. Without them, it is drawn the normal way, which is slower.
- Browser builds are trimmed with `TrimMode=full`. The TeeChart assemblies include their own trimmer settings, so the project needs no `TrimmerRootAssembly` lines.
- Don't build the browser project as administrator. Doing so can leave files in `obj` that a normal build can't overwrite, and the build then fails with an `emcc` error. To fix it, delete the project's `obj` folder from an administrator prompt.
