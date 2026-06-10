using MotorTestSys.Services;
using MotorTestSys.ViewModels.Login;
using MotorTestSys.ViewModels.Main;

namespace MotorTestSys.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IAuthService _authService = new AuthService();
    private readonly IDataService _dataService = new InMemoryDataService();

    public MainWindowViewModel()
    {
        CurrentViewModel = new LoginViewModel(_authService, ShowMainShell);
    }

    public ViewModelBase CurrentViewModel { get; private set; }

    private void ShowMainShell(string username)
    {
        CurrentViewModel = new MainShellViewModel(username, _dataService);
        OnPropertyChanged(nameof(CurrentViewModel));
    }
}
