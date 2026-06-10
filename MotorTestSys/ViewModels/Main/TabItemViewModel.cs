using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MotorTestSys.ViewModels.Main;

public partial class TabItemViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool isSelected;

    public TabItemViewModel(string title, string icon, ViewModelBase content)
    {
        Title = title;
        Icon = icon;
        Content = content;
    }

    public string Title { get; }
    public string Icon { get; }
    public ViewModelBase Content { get; }
    public IRelayCommand<TabItemViewModel>? CloseCommand { get; set; }
}
