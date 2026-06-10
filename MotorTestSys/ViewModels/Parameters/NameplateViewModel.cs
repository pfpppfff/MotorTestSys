using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MotorTestSys.Messages;
using MotorTestSys.Models;
using MotorTestSys.Services;
using MotorTestSys.ViewModels.Tests;

namespace MotorTestSys.ViewModels.Parameters;

public partial class NameplateViewModel : ViewModelBase
{
    private readonly IDataService _dataService;
    private readonly ITabService _tabService;

    [ObservableProperty]
    private MotorParameters parameters = new();

    [ObservableProperty]
    private string saveStatus = string.Empty;

    public NameplateViewModel(IDataService dataService, ITabService tabService)
    {
        _dataService = dataService;
        _tabService = tabService;
    }

    public IReadOnlyList<string> DutyTypeOptions { get; } = new[] { "S1", "S2", "S3", "S4", "S5", "S6", "S7", "S8", "S9" };
    public IReadOnlyList<string> ConnectionOptions { get; } = new[] { "Y", "△", "Y/△" };
    public IReadOnlyList<string> InsulationClassOptions { get; } = new[] { "A", "E", "B", "F", "H" };
    public IReadOnlyList<string> ProtectionClassOptions { get; } = new[] { "IP23", "IP44", "IP54", "IP55", "IP56", "IP65", "IP66" };

    [RelayCommand]
    private async Task SaveAsync()
    {
        var snapshot = Parameters.Clone();
        await _dataService.SaveMotorParametersAsync(snapshot);
        WeakReferenceMessenger.Default.Send(new NameplateSavedMessage(snapshot));

        var tab = _tabService.OpenTab("测试项目", string.Empty, new TestContainerViewModel(snapshot, "基本信息"));
        SaveStatus = $"已保存并切换到测试项目：{DateTime.Now:HH:mm:ss}";
        _tabService.ActiveTab = tab;
    }
}
