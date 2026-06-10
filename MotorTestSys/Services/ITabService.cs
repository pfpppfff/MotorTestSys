using System.Collections.ObjectModel;
using MotorTestSys.ViewModels;
using MotorTestSys.ViewModels.Main;

namespace MotorTestSys.Services;

public interface ITabService
{
    ObservableCollection<TabItemViewModel> Tabs { get; }
    TabItemViewModel? ActiveTab { get; set; }
    TabItemViewModel OpenTab(string title, string icon, ViewModelBase content, bool activate = true);
    void CloseTab(TabItemViewModel tab);
}
