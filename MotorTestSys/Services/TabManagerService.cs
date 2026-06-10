using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using MotorTestSys.ViewModels;
using MotorTestSys.ViewModels.Main;

namespace MotorTestSys.Services;

public partial class TabManagerService : ObservableObject, ITabService
{
    [ObservableProperty]
    private TabItemViewModel? activeTab;

    public ObservableCollection<TabItemViewModel> Tabs { get; } = new();

    partial void OnActiveTabChanged(TabItemViewModel? value)
    {
        foreach (var tab in Tabs)
        {
            tab.IsSelected = ReferenceEquals(tab, value);
        }
    }

    public TabItemViewModel OpenTab(string title, string icon, ViewModelBase content, bool activate = true)
    {
        var existing = Tabs.FirstOrDefault(tab => tab.Title == title);
        if (existing is not null)
        {
            if (activate)
            {
                ActiveTab = existing;
            }

            return existing;
        }

        var tab = new TabItemViewModel(title, icon, content);
        Tabs.Add(tab);
        if (activate)
        {
            ActiveTab = tab;
        }

        return tab;
    }

    public void CloseTab(TabItemViewModel tab)
    {
        var index = Tabs.IndexOf(tab);
        if (index < 0)
        {
            return;
        }

        Tabs.RemoveAt(index);
        if (ReferenceEquals(ActiveTab, tab))
        {
            ActiveTab = Tabs.Count == 0 ? null : Tabs[System.Math.Clamp(index - 1, 0, Tabs.Count - 1)];
        }
        else
        {
            OnActiveTabChanged(ActiveTab);
        }
    }
}
