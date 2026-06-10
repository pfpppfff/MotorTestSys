using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MotorTestSys.Messages;
using MotorTestSys.Models;
using MotorTestSys.ViewModels.Main;

namespace MotorTestSys.ViewModels.Tests;

public partial class TestContainerViewModel : ViewModelBase, IRecipient<NameplateSavedMessage>
{
    private static readonly string[] TestNames =
    {
        "基本信息",
        "一般试验",
        "堵转试验",
        "空载试验",
        "温升试验",
        "负载试验",
        "最大最小转矩",
        "超速试验",
        "短时过转矩试验",
        "绕组检查试验",
        "噪声测试",
        "振动试验",
        "汇总报告"
    };

    public TestContainerViewModel(string initialPage = "基本信息")
        : this(null, initialPage)
    {
    }

    public TestContainerViewModel(MotorParameters? parameters, string initialPage = "基本信息")
    {
        Parameters = parameters ?? new MotorParameters();
        InternalTabs = new ObservableCollection<TabItemViewModel>();
        NavigationItems = new ObservableCollection<InternalNavItemViewModel>();

        foreach (var name in TestNames)
        {
            var localName = name;
            NavigationItems.Add(new InternalNavItemViewModel(localName, new RelayCommand(() => OpenInternalTab(localName))));
        }

        WeakReferenceMessenger.Default.Register(this);
        OpenInternalTab(initialPage);
    }

    public MotorParameters Parameters { get; private set; }
    public ObservableCollection<InternalNavItemViewModel> NavigationItems { get; }
    public ObservableCollection<TabItemViewModel> InternalTabs { get; }

    private TabItemViewModel? activeInternalTab;
    public TabItemViewModel? ActiveInternalTab
    {
        get => activeInternalTab;
        set
        {
            if (SetProperty(ref activeInternalTab, value))
            {
                foreach (var tab in InternalTabs)
                {
                    tab.IsSelected = ReferenceEquals(tab, value);
                }

                SelectInternalNavigation(value?.Title);
            }
        }
    }

    [RelayCommand]
    private void SelectInternalTab(TabItemViewModel? tab)
    {
        if (tab is not null)
        {
            ActiveInternalTab = tab;
        }
    }

    [RelayCommand]
    private void CloseInternalTab(TabItemViewModel? tab)
    {
        if (tab is null)
        {
            return;
        }

        var index = InternalTabs.IndexOf(tab);
        InternalTabs.Remove(tab);
        ActiveInternalTab = InternalTabs.Count == 0 ? null : InternalTabs[System.Math.Clamp(index - 1, 0, InternalTabs.Count - 1)];
    }

    public void Receive(NameplateSavedMessage message)
    {
        Parameters = message.Value.Clone();
        OnPropertyChanged(nameof(Parameters));
        foreach (var tab in InternalTabs)
        {
            if (tab.Content is IMotorParametersConsumer consumer)
            {
                consumer.UpdateParameters(Parameters);
            }
        }
    }

    private void OpenInternalTab(string title)
    {
        foreach (var tab in InternalTabs)
        {
            if (tab.Title == title)
            {
                ActiveInternalTab = tab;
                return;
            }
        }

        ViewModelBase content = title switch
        {
            "基本信息" => new TestInfoViewModel(Parameters),
            "一般试验" => new GeneralTestViewModel(Parameters),
            "负载试验" => new PerformanceTestViewModel(Parameters),
            _ => new TestFormViewModel(title)
        };

        var item = new TabItemViewModel(title, string.Empty, content)
        {
            CloseCommand = CloseInternalTabCommand
        };
        InternalTabs.Add(item);
        ActiveInternalTab = item;
    }

    private void SelectInternalNavigation(string? title)
    {
        foreach (var item in NavigationItems)
        {
            item.IsSelected = item.Title == title;
        }
    }
}
