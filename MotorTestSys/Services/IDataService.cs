using System.Collections.Generic;
using System.Threading.Tasks;
using MotorTestSys.Models;

namespace MotorTestSys.Services;

public interface IDataService
{
    Task SaveMotorParametersAsync(MotorParameters parameters);
    Task<IReadOnlyList<MotorParameters>> QueryMotorParametersAsync();
}
