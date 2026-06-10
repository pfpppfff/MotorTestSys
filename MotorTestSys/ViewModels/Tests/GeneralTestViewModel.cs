using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MotorTestSys.Models;

namespace MotorTestSys.ViewModels.Tests;

public partial class GeneralTestViewModel : ViewModelBase, IMotorParametersConsumer
{
    private readonly Random _random = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ConnectionName))]
    [NotifyPropertyChangedFor(nameof(IsDeltaConnection))]
    [NotifyPropertyChangedFor(nameof(Ru))]
    [NotifyPropertyChangedFor(nameof(Rv))]
    [NotifyPropertyChangedFor(nameof(Rw))]
    [NotifyPropertyChangedFor(nameof(PhaseAverageResistance))]
    [NotifyPropertyChangedFor(nameof(ReferencePhaseAverageResistance))]
    private MotorParameters parameters;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AverageResistance))]
    [NotifyPropertyChangedFor(nameof(UnbalancePercent))]
    [NotifyPropertyChangedFor(nameof(Ru))]
    [NotifyPropertyChangedFor(nameof(Rv))]
    [NotifyPropertyChangedFor(nameof(Rw))]
    [NotifyPropertyChangedFor(nameof(PhaseAverageResistance))]
    [NotifyPropertyChangedFor(nameof(ReferencePhaseAverageResistance))]
    private double ruv = 4.58000;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AverageResistance))]
    [NotifyPropertyChangedFor(nameof(UnbalancePercent))]
    [NotifyPropertyChangedFor(nameof(Ru))]
    [NotifyPropertyChangedFor(nameof(Rv))]
    [NotifyPropertyChangedFor(nameof(Rw))]
    [NotifyPropertyChangedFor(nameof(PhaseAverageResistance))]
    [NotifyPropertyChangedFor(nameof(ReferencePhaseAverageResistance))]
    private double rvw = 4.50620;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AverageResistance))]
    [NotifyPropertyChangedFor(nameof(UnbalancePercent))]
    [NotifyPropertyChangedFor(nameof(Ru))]
    [NotifyPropertyChangedFor(nameof(Rv))]
    [NotifyPropertyChangedFor(nameof(Rw))]
    [NotifyPropertyChangedFor(nameof(PhaseAverageResistance))]
    [NotifyPropertyChangedFor(nameof(ReferencePhaseAverageResistance))]
    private double rwu = 4.57850;

    [ObservableProperty]
    private double windingTemperature = 16.5;

    [ObservableProperty]
    private double ambientTemperature = 14.4;

    [ObservableProperty]
    private GeneralTestTemperatureRow? selectedTemperatureRow;

    public GeneralTestViewModel()
        : this(new MotorParameters())
    {
    }

    public GeneralTestViewModel(MotorParameters parameters)
    {
        this.parameters = parameters;
        TemperatureRows = new ObservableCollection<GeneralTestTemperatureRow>
        {
            CreateTemperatureRow(1, new TimeOnly(9, 14, 0))
        };

        InsulationRows = new ObservableCollection<GeneralTestInsulationRow>
        {
            new("冷态", 500.00),
            new("热态", 500.00)
        };

        VoltageRows = new ObservableCollection<GeneralTestVoltageRow>
        {
            new("冷态", 1760.0),
            new("热态", 1760.0)
        };
    }

    public ObservableCollection<GeneralTestTemperatureRow> TemperatureRows { get; }
    public ObservableCollection<GeneralTestInsulationRow> InsulationRows { get; }
    public ObservableCollection<GeneralTestVoltageRow> VoltageRows { get; }

    public string ConnectionName => string.IsNullOrWhiteSpace(Parameters.Connection) ? "Y" : Parameters.Connection;

    public bool IsDeltaConnection => string.Equals(ConnectionName, "△", StringComparison.OrdinalIgnoreCase);

    public double AverageResistance => Math.Round((Ruv + Rvw + Rwu) / 3d, 5);

    public double ReferencePhaseAverageResistance => Math.Round(IsDeltaConnection ? AverageResistance * 1.5d : AverageResistance * 0.5d, 5);

    public double PhaseAverageResistance => Math.Round((Ru + Rv + Rw) / 3d, 5);

    public double UnbalancePercent
    {
        get
        {
            var average = AverageResistance;
            if (average == 0)
            {
                return 0;
            }

            var maximum = Math.Max(Ruv, Math.Max(Rvw, Rwu));
            var minimum = Math.Min(Ruv, Math.Min(Rvw, Rwu));
            return Math.Round((maximum - minimum) / average * 100d, 4);
        }
    }

    public double Ru => RoundResistance(CalculatePhaseResistance(PhaseResistance.U));

    public double Rv => RoundResistance(CalculatePhaseResistance(PhaseResistance.V));

    public double Rw => RoundResistance(CalculatePhaseResistance(PhaseResistance.W));

    public void UpdateParameters(MotorParameters parameters)
    {
        Parameters = parameters;
        Recalculate();
        RecalculateTemperatureRows();
    }

    [RelayCommand]
    private void Collect()
    {
        Ruv = CollectResistanceValue(Ruv);
        Rvw = CollectResistanceValue(Rvw);
        Rwu = CollectResistanceValue(Rwu);
        AmbientTemperature = CollectTemperatureValue(AmbientTemperature);
        WindingTemperature = CollectTemperatureValue(WindingTemperature);

        var row = CreateTemperatureRow(TemperatureRows.Count + 1, TimeOnly.FromDateTime(DateTime.Now));
        TemperatureRows.Add(row);
        SelectedTemperatureRow = row;
    }

    [RelayCommand]
    private void CollectRuv()
    {
        Ruv = CollectResistanceValue(Ruv);
    }

    [RelayCommand]
    private void CollectRvw()
    {
        Rvw = CollectResistanceValue(Rvw);
    }

    [RelayCommand]
    private void CollectRwu()
    {
        Rwu = CollectResistanceValue(Rwu);
    }

    [RelayCommand]
    private void Recalculate()
    {
        OnPropertyChanged(nameof(AverageResistance));
        OnPropertyChanged(nameof(UnbalancePercent));
        OnPropertyChanged(nameof(Ru));
        OnPropertyChanged(nameof(Rv));
        OnPropertyChanged(nameof(Rw));
        OnPropertyChanged(nameof(PhaseAverageResistance));
        OnPropertyChanged(nameof(ReferencePhaseAverageResistance));
        OnPropertyChanged(nameof(ConnectionName));
        OnPropertyChanged(nameof(IsDeltaConnection));
    }

    [RelayCommand]
    private void DeleteTemperatureRecord()
    {
        if (TemperatureRows.Count == 0)
        {
            return;
        }

        var row = SelectedTemperatureRow ?? TemperatureRows[^1];
        TemperatureRows.Remove(row);
        ReindexTemperatureRows();
        SelectedTemperatureRow = TemperatureRows.Count > 0 ? TemperatureRows[^1] : null;
    }

    private GeneralTestTemperatureRow CreateTemperatureRow(int index, TimeOnly testTime)
    {
        return new GeneralTestTemperatureRow(
            index.ToString(),
            testTime.ToString("HH:mm:ss"),
            Math.Round(WindingTemperature, 1),
            Math.Round(AmbientTemperature, 1),
            Math.Round(Ruv, 5),
            Math.Round(Rvw, 5),
            Math.Round(Rwu, 5),
            Ru,
            Rv,
            Rw,
            AverageResistance,
            PhaseAverageResistance,
            ReferencePhaseAverageResistance,
            UnbalancePercent,
            ConnectionName);
    }

    private double CollectResistanceValue(double current)
    {
        var baseline = current > 0 ? current : 4.5d;
        return Math.Round(baseline * (0.995d + _random.NextDouble() * 0.01d), 5);
    }

    private double CollectTemperatureValue(double current)
    {
        return Math.Round(Math.Max(0d, current + (_random.NextDouble() - 0.5d) * 0.4d), 1);
    }

    private void ReindexTemperatureRows()
    {
        for (var i = 0; i < TemperatureRows.Count; i++)
        {
            var row = TemperatureRows[i];
            var index = (i + 1).ToString();
            if (row.Index != index)
            {
                TemperatureRows[i] = row with { Index = index };
            }
        }
    }

    private void RecalculateTemperatureRows()
    {
        for (var i = 0; i < TemperatureRows.Count; i++)
        {
            TemperatureRows[i] = RecalculateTemperatureRow(TemperatureRows[i]);
        }
    }

    private GeneralTestTemperatureRow RecalculateTemperatureRow(GeneralTestTemperatureRow row)
    {
        var result = CalculateResistanceResult(row.Ruv, row.Rvw, row.Rwu);
        return row with
        {
            Ru = result.Ru,
            Rv = result.Rv,
            Rw = result.Rw,
            Average = result.TerminalAverage,
            PhaseAverage = result.PhaseAverage,
            ReferencePhaseAverage = result.ReferencePhaseAverage,
            UnbalancePercent = result.UnbalancePercent,
            Connection = ConnectionName
        };
    }

    private double CalculatePhaseResistance(PhaseResistance phase)
    {
        var result = CalculateResistanceResult(Ruv, Rvw, Rwu);
        return phase switch
        {
            PhaseResistance.U => result.Ru,
            PhaseResistance.V => result.Rv,
            _ => result.Rw
        };
    }

    private ResistanceResult CalculateResistanceResult(double ruvValue, double rvwValue, double rwuValue)
    {
        var terminalAverage = RoundResistance((ruvValue + rvwValue + rwuValue) / 3d);
        var rmed = (ruvValue + rvwValue + rwuValue) / 2d;

        double ru;
        double rv;
        double rw;
        if (IsDeltaConnection)
        {
            ru = CalculateDeltaPhaseResistance(rvwValue, rwuValue, ruvValue, rmed - ruvValue, rmed);
            rv = CalculateDeltaPhaseResistance(rwuValue, ruvValue, rvwValue, rmed - rvwValue, rmed);
            rw = CalculateDeltaPhaseResistance(ruvValue, rvwValue, rwuValue, rmed - rwuValue, rmed);
        }
        else
        {
            ru = rmed - rvwValue;
            rv = rmed - rwuValue;
            rw = rmed - ruvValue;
        }

        ru = RoundResistance(ru);
        rv = RoundResistance(rv);
        rw = RoundResistance(rw);
        var phaseAverage = RoundResistance((ru + rv + rw) / 3d);
        var referencePhaseAverage = RoundResistance(IsDeltaConnection ? terminalAverage * 1.5d : terminalAverage * 0.5d);
        var unbalancePercent = CalculateUnbalancePercent(ruvValue, rvwValue, rwuValue, terminalAverage);

        return new ResistanceResult(ru, rv, rw, terminalAverage, phaseAverage, referencePhaseAverage, unbalancePercent);
    }

    private static double CalculateDeltaPhaseResistance(double adjacentA, double adjacentB, double measured, double denominator, double rmed)
    {
        if (Math.Abs(denominator) < 0.000000001d)
        {
            return 0d;
        }

        return adjacentA * adjacentB / denominator + measured - rmed;
    }

    private static double CalculateUnbalancePercent(double ruvValue, double rvwValue, double rwuValue, double terminalAverage)
    {
        if (terminalAverage == 0)
        {
            return 0;
        }

        var maximum = Math.Max(ruvValue, Math.Max(rvwValue, rwuValue));
        var minimum = Math.Min(ruvValue, Math.Min(rvwValue, rwuValue));
        return Math.Round((maximum - minimum) / terminalAverage * 100d, 4);
    }

    private static double RoundResistance(double value)
    {
        return Math.Round(value, 5);
    }

    private enum PhaseResistance
    {
        U,
        V,
        W
    }

    private sealed record ResistanceResult(
        double Ru,
        double Rv,
        double Rw,
        double TerminalAverage,
        double PhaseAverage,
        double ReferencePhaseAverage,
        double UnbalancePercent);
}

public sealed record GeneralTestTemperatureRow(
    string Index,
    string TestTime,
    double WindingTemperature,
    double AmbientTemperature,
    double Ruv,
    double Rvw,
    double Rwu,
    double Ru,
    double Rv,
    double Rw,
    double Average,
    double PhaseAverage,
    double ReferencePhaseAverage,
    double UnbalancePercent,
    string Connection);

public sealed record GeneralTestInsulationRow(string State, double Voltage);

public sealed record GeneralTestVoltageRow(string State, double Voltage);
