using CommunityToolkit.Mvvm.ComponentModel;

namespace MotorTestSys.ViewModels.Tests;

public partial class DashboardMetricViewModel : ViewModelBase
{
    [ObservableProperty]
    private double value;

    public DashboardMetricViewModel(string name, string unit, double value)
    {
        Name = name;
        Unit = unit;
        Value = value;
    }

    public string Name { get; }
    public string Unit { get; }
}
