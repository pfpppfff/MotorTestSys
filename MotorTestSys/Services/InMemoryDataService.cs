using System.Collections.Generic;
using System.Threading.Tasks;
using MotorTestSys.Models;

namespace MotorTestSys.Services;

public sealed class InMemoryDataService : IDataService
{
    private readonly List<MotorParameters> _parameters = new();

    public Task SaveMotorParametersAsync(MotorParameters parameters)
    {
        _parameters.Add(parameters.Clone());
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<MotorParameters>> QueryMotorParametersAsync()
    {
        return Task.FromResult<IReadOnlyList<MotorParameters>>(_parameters);
    }
}
