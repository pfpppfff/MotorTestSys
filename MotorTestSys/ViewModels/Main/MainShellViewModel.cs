using System;
using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MotorTestSys.Services;
using MotorTestSys.ViewModels.Data;
using MotorTestSys.ViewModels.Parameters;
using MotorTestSys.ViewModels.Settings;
using MotorTestSys.ViewModels.Tests;

namespace MotorTestSys.ViewModels.Main;

public partial class MainShellViewModel : ViewModelBase
{
    private readonly IDataService _dataService;
    private readonly TabManagerService _tabService = new();
    private readonly DispatcherTimer _clockTimer;
    private int _tickCount;

    [ObservableProperty]
    private bool isSidebarExpanded = true;

    [ObservableProperty]
    private string currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

    public MainShellViewModel(string username, IDataService dataService)
    {
        Username = username;
        _dataService = dataService;
        Tabs = _tabService.Tabs;
        Tabs.CollectionChanged += (_, _) => EnsureTabCloseCommands();
        _tabService.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(TabManagerService.ActiveTab))
            {
                EnsureTabCloseCommands();
                SyncNavigationToActiveTab();
                OnPropertyChanged(nameof(ActiveTab));
            }
        };

        PlcStatuses = new ObservableCollection<StatusIndicatorViewModel>
        {
            new("PLC1", true),
            new("PLC2", true),
            new("PLC3", false)
        };
        NavigationItems = BuildNavigation();

        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clockTimer.Tick += (_, _) => TickStatus();
        _clockTimer.Start();

        SelectNavigation(FindNavigation("参数名牌"), OpenNameplate);
    }

    public string Username { get; }
    public ObservableCollection<TabItemViewModel> Tabs { get; }
    public ObservableCollection<NavigationItemViewModel> NavigationItems { get; }
    public ObservableCollection<StatusIndicatorViewModel> PlcStatuses { get; }

    public TabItemViewModel? ActiveTab
    {
        get => _tabService.ActiveTab;
        set
        {
            if (_tabService.ActiveTab != value)
            {
                _tabService.ActiveTab = value;
                OnPropertyChanged();
            }
        }
    }

    [RelayCommand]
    private void ToggleSidebar()
    {
        IsSidebarExpanded = !IsSidebarExpanded;
    }

    [RelayCommand]
    private void ToggleNavigationGroup(NavigationItemViewModel? item)
    {
        if (item is not null)
        {
            item.IsExpanded = !item.IsExpanded;
        }
    }

    [RelayCommand]
    private void SelectTab(TabItemViewModel? tab)
    {
        if (tab is not null)
        {
            ActiveTab = tab;
        }
    }

    [RelayCommand]
    private void CloseTab(TabItemViewModel? tab)
    {
        if (tab is null)
        {
            return;
        }

        _tabService.CloseTab(tab);
        OnPropertyChanged(nameof(ActiveTab));
    }

    [RelayCommand]
    private void Logout()
    {
        // Real session reset can be connected here once authentication storage is introduced.
    }

    private ObservableCollection<NavigationItemViewModel> BuildNavigation()
    {
        var test = new NavigationItemViewModel("测试试验", "⌁");
        var nameplate = new NavigationItemViewModel("参数名牌");
        var testProject = new NavigationItemViewModel("测试项目");
        nameplate.Command = new RelayCommand(() => SelectNavigation(nameplate, OpenNameplate));
        testProject.Command = new RelayCommand(() => SelectNavigation(testProject, OpenTestContainer));
        test.Children.Add(nameplate);
        test.Children.Add(testProject);

        var data = new NavigationItemViewModel("数据管理", "▰");
        var records = new NavigationItemViewModel("数据查询");
        records.Command = new RelayCommand(() => SelectNavigation(records, OpenDataManagement));
        data.Children.Add(records);

        var settings = new NavigationItemViewModel("参数设置", "⚙");
        var users = new NavigationItemViewModel("用户管理");
        var system = new NavigationItemViewModel("系统设置");
        users.Command = new RelayCommand(() => SelectNavigation(users, OpenUserManagement));
        system.Command = new RelayCommand(() => SelectNavigation(system, OpenSystemSettings));
        settings.Children.Add(users);
        settings.Children.Add(system);

        return new ObservableCollection<NavigationItemViewModel> { test, data, settings };
    }

    private void SelectNavigation(NavigationItemViewModel? item, Action action)
    {
        ClearNavigationSelection();
        if (item is not null)
        {
            item.IsSelected = true;
        }

        action();
    }

    private void ClearNavigationSelection()
    {
        foreach (var group in NavigationItems)
        {
            group.IsSelected = false;
            foreach (var child in group.Children)
            {
                child.IsSelected = false;
            }
        }
    }

    private NavigationItemViewModel? FindNavigation(string title)
    {
        foreach (var group in NavigationItems)
        {
            foreach (var child in group.Children)
            {
                if (child.Title == title)
                {
                    return child;
                }
            }
        }

        return null;
    }

    private void OpenNameplate()
    {
        OpenTab("参数名牌", string.Empty, new NameplateViewModel(_dataService, _tabService));
    }

    private void OpenTestContainer()
    {
        OpenTab("测试项目", string.Empty, new TestContainerViewModel("基本信息"));
    }

    private void OpenDataManagement()
    {
        OpenTab("数据查询", string.Empty, new DataManagementViewModel());
    }

    private void OpenUserManagement()
    {
        OpenTab("用户管理", string.Empty, new UserManagementViewModel());
    }

    private void OpenSystemSettings()
    {
        OpenTab("系统设置", string.Empty, new SystemSettingsViewModel());
    }

    private void OpenTab(string title, string icon, ViewModelBase viewModel)
    {
        var tab = _tabService.OpenTab(title, icon, viewModel);
        tab.CloseCommand = CloseTabCommand;
        OnPropertyChanged(nameof(ActiveTab));
    }

    private void EnsureTabCloseCommands()
    {
        foreach (var tab in Tabs)
        {
            tab.CloseCommand ??= CloseTabCommand;
        }
    }

    private void SyncNavigationToActiveTab()
    {
        var title = ActiveTab?.Title;
        var item = string.IsNullOrWhiteSpace(title) ? null : FindNavigation(title);
        if (item is null)
        {
            return;
        }

        ClearNavigationSelection();
        item.IsSelected = true;
    }

    private void TickStatus()
    {
        CurrentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        _tickCount++;
        if (_tickCount % 5 == 0)
        {
            PlcStatuses[2].IsOnline = !PlcStatuses[2].IsOnline;
        }
    }
}
