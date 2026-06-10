using System;

namespace MotorTestSys.Models;

public class MotorParameters
{
    public string Model { get; set; } = "YBX3-160M-4";
    public int Poles { get; set; } = 4;
    public string DutyType { get; set; } = "S1";
    public string Connection { get; set; } = "Y";
    public string InsulationClass { get; set; } = "F";
    public string ProtectionClass { get; set; } = "IP55";
    public double K1 { get; set; } = 1.0;
    public double K2 { get; set; } = 1.0;
    public double Weight { get; set; } = 128;
    public string Trademark { get; set; } = "MotorTest";
    public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset ReceivedDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset ProductionDate { get; set; } = DateTimeOffset.Now;
    public double RatedFrequency { get; set; } = 50;
    public double RatedVoltage { get; set; } = 380;
    public double RatedCurrent { get; set; } = 31.2;
    public double RatedSpeed { get; set; } = 1480;
    public double RatedTorque { get; set; } = 95;
    public double RatedPower { get; set; } = 15;
    public double RatedEfficiency { get; set; } = 92.5;
    public double PowerFactor { get; set; } = 0.86;

    public MotorParameters Clone()
    {
        return (MotorParameters)MemberwiseClone();
    }
}
