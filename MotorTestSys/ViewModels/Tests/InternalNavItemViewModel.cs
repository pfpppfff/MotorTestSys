using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MotorTestSys.ViewModels.Tests;

public partial class InternalNavItemViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool isSelected;

    public InternalNavItemViewModel(string title, IRelayCommand command)
    {
        Title = title;
        Command = command;
    }

    public string Title { get; }
    public IRelayCommand Command { get; }
}
