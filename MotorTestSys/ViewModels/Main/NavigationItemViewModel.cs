using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MotorTestSys.ViewModels.Main;

public partial class NavigationItemViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool isSelected;

    [ObservableProperty]
    private bool isExpanded = true;

    public NavigationItemViewModel(string title, string icon = "", IRelayCommand? command = null)
    {
        Title = title;
        Icon = icon;
        Command = command;
    }

    public string Title { get; }
    public string Icon { get; }
    public IRelayCommand? Command { get; set; }
    public ObservableCollection<NavigationItemViewModel> Children { get; } = new();
}
