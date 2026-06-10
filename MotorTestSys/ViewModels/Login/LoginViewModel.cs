using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MotorTestSys.Services;

namespace MotorTestSys.ViewModels.Login;

public partial class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private readonly Action<string> _onLoginSucceeded;

    [ObservableProperty]
    private string username = "admin";

    [ObservableProperty]
    private string password = "admin";

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public LoginViewModel(IAuthService authService, Action<string> onLoginSucceeded)
    {
        _authService = authService;
        _onLoginSucceeded = onLoginSucceeded;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;
        if (await _authService.LoginAsync(Username, Password))
        {
            _onLoginSucceeded(Username);
            return;
        }

        ErrorMessage = "用户名或密码错误";
    }
}
