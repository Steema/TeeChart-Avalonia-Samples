using CommunityToolkit.Mvvm.ComponentModel;

namespace BrowserCharts.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "TeeChart in Avalonia Browser";

}
