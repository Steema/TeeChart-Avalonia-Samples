
using Avalonia;
using Avalonia.Controls;
using Steema.TeeChart.Styles;
using System;
using System.Drawing;

namespace BrowserCharts.Views;

public partial class MainView : UserControl
{
  private Steema.TeeChart.Styles.Surface Surface1;
  private Steema.TeeChart.Styles.Sunburst SunBurst1;
  public MainView()
  {
    InitializeComponent();
    modifychart1();
    modifychart2();
    modifychart3();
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
    };

    Surface1.Pen.Visible = false;

    Surface1.FillSampleValues(400);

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