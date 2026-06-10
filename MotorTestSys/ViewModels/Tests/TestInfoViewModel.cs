using CommunityToolkit.Mvvm.ComponentModel;
using MotorTestSys.Models;

namespace MotorTestSys.ViewModels.Tests;

public partial class TestInfoViewModel : ViewModelBase, IMotorParametersConsumer
{
    [ObservableProperty]
    private MotorParameters parameters;

    public TestInfoViewModel(MotorParameters parameters)
    {
        this.parameters = parameters;
    }

    public void UpdateParameters(MotorParameters parameters)
    {
        Parameters = parameters;
    }
}
