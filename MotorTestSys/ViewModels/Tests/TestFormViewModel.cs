namespace MotorTestSys.ViewModels.Tests;

public sealed class TestFormViewModel : ViewModelBase
{
    public TestFormViewModel(string title)
    {
        Title = title;
    }

    public string Title { get; }
}
