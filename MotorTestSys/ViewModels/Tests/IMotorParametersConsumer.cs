using MotorTestSys.Models;

namespace MotorTestSys.ViewModels.Tests;

public interface IMotorParametersConsumer
{
    void UpdateParameters(MotorParameters parameters);
}
