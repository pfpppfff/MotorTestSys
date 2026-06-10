using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MotorTestSys.Models;

namespace MotorTestSys.ViewModels.Tests;

public partial class PerformanceTestViewModel : ViewModelBase, IMotorParametersConsumer
{
    private readonly Random _random = new();

    [ObservableProperty]
    private MotorParameters parameters;

    public PerformanceTestViewModel(MotorParameters parameters)
    {
        this.parameters = parameters;
        Metrics = new ObservableCollection<DashboardMetricViewModel>
        {
            new("流量", "m³/h", 42.6),
            new("扬程", "m", 28.4),
            new("转速", "rpm", parameters.RatedSpeed),
            new("电压", "V", parameters.RatedVoltage),
            new("电流", "A", parameters.RatedCurrent),
            new("功率", "kW", parameters.RatedPower)
        };
        DataPoints = new ObservableCollection<TestDataPoint>();
        ChartPoints = new ObservableCollection<double> { 45, 67, 52, 74, 61, 83, 70 };
    }

    public ObservableCollection<DashboardMetricViewModel> Metrics { get; }
    public ObservableCollection<TestDataPoint> DataPoints { get; }
    public ObservableCollection<double> ChartPoints { get; }

    public void UpdateParameters(MotorParameters parameters)
    {
        Parameters = parameters;
        Metrics[2].Value = parameters.RatedSpeed;
        Metrics[3].Value = parameters.RatedVoltage;
        Metrics[4].Value = parameters.RatedCurrent;
        Metrics[5].Value = parameters.RatedPower;
    }

    [RelayCommand]
    private void Collect()
    {
        foreach (var metric in Metrics)
        {
            metric.Value = Math.Round(metric.Value * (0.98 + _random.NextDouble() * 0.04), 2);
        }

        var index = DataPoints.Count + 1;
        var flow = Metrics[0].Value;
        var head = Metrics[1].Value;
        var power = Metrics[5].Value;
        DataPoints.Add(new TestDataPoint
        {
            Index = index,
            Flow = flow,
            Head = head,
            Speed = Metrics[2].Value,
            Voltage = Metrics[3].Value,
            Current = Metrics[4].Value,
            Power = power,
            Efficiency = Math.Round(82 + _random.NextDouble() * 10, 2),
            ConvertedHead = Math.Round(head * 1.01, 2),
            ConvertedPower = Math.Round(power * 0.99, 2)
        });

        ChartPoints.Add(Math.Round(35 + _random.NextDouble() * 55, 2));
        if (ChartPoints.Count > 12)
        {
            ChartPoints.RemoveAt(0);
        }
    }

    [RelayCommand]
    private void Delete()
    {
        if (DataPoints.Count > 0)
        {
            DataPoints.RemoveAt(DataPoints.Count - 1);
        }
    }

    [RelayCommand]
    private void AddAbove()
    {
        DataPoints.Insert(0, new TestDataPoint { Index = 1, Flow = Metrics[0].Value, Head = Metrics[1].Value });
        for (var i = 0; i < DataPoints.Count; i++)
        {
            DataPoints[i].Index = i + 1;
        }
    }

    [RelayCommand]
    private void Clear()
    {
        DataPoints.Clear();
        ChartPoints.Clear();
    }
}
