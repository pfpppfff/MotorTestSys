using CommunityToolkit.Mvvm.ComponentModel;

namespace MotorTestSys.ViewModels.Main;

public partial class StatusIndicatorViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool isOnline;

    public StatusIndicatorViewModel(string name, bool isOnline)
    {
        Name = name;
        IsOnline = isOnline;
    }

    public string Name { get; }
}
