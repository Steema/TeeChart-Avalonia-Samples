
using Avalonia;
using Avalonia.Controls;
using Steema.TeeChart.Styles;
using System;
using System.Diagnostics;
using System.Drawing;
using TeeChart.Xaml.Avalonia.Series;

namespace BrowserCharts.Views;

public partial class MainView : UserControl
{
  private Steema.TeeChart.Styles.Surface Surface1;
  private Steema.TeeChart.Styles.Sunburst SunBurst1;
  private Steema.TeeChart.Tools.MarksTip marksTip1;

  // Live data on the surface: every value changes before each repaint
  private bool live, liveWaiting;
  private double livePhase, liveMiddle, liveHeight;
  private int liveRepaints;
  private readonly Stopwatch liveClock = new Stopwatch();
  public MainView()
  {
    InitializeComponent();
    modifychart1();
    modifychart2();
    modifychart3();

    liveButton.IsCheckedChanged += (s, e) => SetLive(liveButton.IsChecked == true);
    Surface1.AfterDrawValues += (s, g) => liveRepaints++;
  }

  private void SetLive(bool on)
  {
    live = on;
    liveButton.Content = on ? "Stop live data" : "Start live data";
    liveText.Text = "";
    // Looking for the point under the mouse is slow when the data has just changed
    marksTip1.Active = !on;

    if (on)
    {
      // Keep the new values in the range of the sample values
      liveMiddle = (Surface1.YValues.Maximum + Surface1.YValues.Minimum) / 2;
      liveHeight = (Surface1.YValues.Maximum - Surface1.YValues.Minimum) / 2;
      liveRepaints = 0;
      liveClock.Restart();
      NextFrame();
    }
  }

  private void NextFrame()
  {
    if (!liveWaiting && TopLevel.GetTopLevel(this) is TopLevel top)
    {
      liveWaiting = true;
      top.RequestAnimationFrame(_ =>
      {
        liveWaiting = false;
        if (live)
        {
          UpdateValues();
          NextFrame();
        }
      });
    }
  }

  private void UpdateValues()
  {
    if (TopLevel.GetTopLevel(chart1) == null)
    {
      return; // another tab is showing
    }

    // A moving wave. The grid has X and Z values from 1 to size, so one sine and cosine per grid line is enough
    livePhase += 0.1;
    int size = Surface1.NumXValues;
    double[] waveX = new double[size + 1], waveZ = new double[size + 1];
    for (int i = 0; i <= size; i++)
    {
      waveX[i] = Math.Sin(i * 3 * Math.PI / size + livePhase) * liveHeight;
      waveZ[i] = Math.Cos(i * 3 * Math.PI / size + livePhase * 0.5);
    }

    double[] x = Surface1.XValues.Value, y = Surface1.YValues.Value, z = Surface1.ZValues.Value;
    for (int i = 0; i < Surface1.Count; i++)
    {
      y[i] = liveMiddle + waveX[(int)x[i]] * waveZ[(int)z[i]];
    }
    Surface1.YValues.Modified = true; // the values were changed directly in the array
    chart1.InvalidateVisual();

    double seconds = liveClock.Elapsed.TotalSeconds;
    if (seconds >= 1)
    {
      liveText.Text = $"{liveRepaints / seconds:0} repaints per second";
      liveRepaints = 0;
      liveClock.Restart();
    }
  }

  public void modifychart1()
  {
    chart1.Aspect.View3D = true;
    chart1.Aspect.Chart3DPercent = 50;
    chart1.Aspect.Orthogonal = false;
    chart1.Aspect.Zoom = 70;

    chart1.Panning.Active = false;
    chart1.Zoom.Direction = Steema.TeeChart.ZoomDirections.None;

    chart1.Header.Text = "Drag to rotate";
    chart1.Header.Visible = true;

    chart1.Axes.Depth.Visible = true;

    chart1.Walls.Visible = false;
    chart1.Legend.Visible = false;

    Surface1 = new Steema.TeeChart.Styles.Surface(chart1.Chart)
    {
      Title = "Surface 1",
      PaletteStyle = Steema.TeeChart.Styles.PaletteStyles.Rainbow,
      UseColorRange = false,
      UsePalette = true,
      Transparency = 70,
      UseGpu = true,
    };

    Surface1.Pen.Visible = false;

    Surface1.CellReduction = 0;

    Surface1.FillSampleValues(1000);

    Steema.TeeChart.Tools.LegendPalette legendPalette1;
    legendPalette1 = new Steema.TeeChart.Tools.LegendPalette();
    chart1.Tools.Add(legendPalette1);
    legendPalette1.Series = Surface1;
    legendPalette1.SeriesIndex = 0;
    // Labels on one side only, which leaves more room for the colour strip
    legendPalette1.Axis = Steema.TeeChart.Tools.LegendPaletteAxis.laDefault;
    // Hides the lines between colours. Pen.Visible = false overlaps the colours, which shows on a transparent series
    legendPalette1.Pen.Color = Color.Transparent;

    marksTip1 = new Steema.TeeChart.Tools.MarksTip();
    chart1.Tools.Add(marksTip1);
    marksTip1.Series = Surface1;
    marksTip1.SeriesIndex = 0;
           
    Steema.TeeChart.Themes.BlackIsBackTheme blth = new Steema.TeeChart.Themes.BlackIsBackTheme();
    blth.Apply(chart1.Chart);
    Surface1.Brush.Transparency = 50;

    chart1.Axes.Depth.Increment = 200;

    Steema.TeeChart.Tools.Rotate rotate = new Steema.TeeChart.Tools.Rotate(chart1.Chart);

  }

  public void modifychart2()
  {
    Steema.TeeChart.Styles.Line Line1;
    Steema.TeeChart.Styles.Area Area1;

    chart2.Aspect.View3D = false;

    chart2.Panning.Active = false;
    chart2.Zoom.Direction = Steema.TeeChart.ZoomDirections.None;

    chart2.Header.Visible = false;

    chart2.Axes.Depth.Visible = true;

    chart2.Walls.Visible = false;
    chart2.Legend.Visible = false;

    Area1 = new Steema.TeeChart.Styles.Area(chart2.Chart)
    {
      Title = "Area 1",
      Transparency = 70,
      Smoothed = true,
    };

    Line1 = new Steema.TeeChart.Styles.Line(chart2.Chart)
    {
      Title = "Line 1",
      Transparency = 70,
    };

    Line1.LinePen.Width = 2;

    Line1.FillSampleValues(100);
    Area1.FillSampleValues(100);

    //Steema.TeeChart.Tools.Rotate rotate = new Steema.TeeChart.Tools.Rotate(chart2.Chart);

  }

  public void modifychart3()
  {
    chart3.Aspect.View3D = true;
    chart3.Aspect.Chart3DPercent = 40;
    chart3.Aspect.Orthogonal = false;
    chart3.Aspect.Zoom = 80;

    chart3.Panning.Active = false;
    chart3.Zoom.Direction = Steema.TeeChart.ZoomDirections.None;

    chart3.Header.Visible = false;

    chart3.Axes.Depth.Visible = true;

    chart3.Walls.Visible = false;
    chart3.Legend.Visible = false;

    SunBurst1 = Build(chart3);
    
  }

  // "Teams by country and department": branches end at different depths
  public static Sunburst Build(Steema.TeeChart.Avalonia.TChart chart)
  {
    chart.Aspect.View3D = false;
    chart.Header.Text = "Teams by country and department";
    var s = new Sunburst(chart.Chart);
    int root = s.Add("Teams", -1, 0);

    int de = s.Add("Germany", root, 0, Hex("#3478c8"));
    int tech = s.Add("Technology", de, 0);
    int dev = s.Add("Development", tech, 0);
    s.Add("Web", dev, 8);
    s.Add("Windows", dev, 6);
    s.Add("Testing", tech, 5);
    int sales = s.Add("Sales", de, 0);
    s.Add("Marketing", sales, 7);
    s.Add("Analytics", sales, 5);

    int uk = s.Add("UK", root, 0, Hex("#df5c8d"));
    s.AddPath("Teams/UK/Support/Helpdesk", 9);
    s.AddPath("Teams/UK/Support/Field", 6);
    s.AddPath("Teams/UK/Finance", 10);

    int us = s.Add("USA", root, 0, Hex("#00b5a6"));
    s.AddPath("Teams/USA/Technology/Cloud", 12);
    s.AddPath("Teams/USA/Technology/Mobile", 7);
    s.AddPath("Teams/USA/Sales/East", 8);
    s.AddPath("Teams/USA/Sales/West", 6);

    int india = s.Add("India", root, 0, Hex("#f8b77f"));
    s.AddPath("Teams/India/Development/Web", 11);
    s.AddPath("Teams/India/Development/Data", 9);
    s.AddPath("Teams/India/Operations", 6);
    return s;
  }

  static Color Hex(string hex)
  {
    int v = Convert.ToInt32(hex.TrimStart('#'), 16);
    return Color.FromArgb(255, (byte)(v >> 16), (byte)(v >> 8), (byte)v);
  }
}