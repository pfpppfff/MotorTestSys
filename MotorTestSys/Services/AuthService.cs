using System.Threading.Tasks;

namespace MotorTestSys.Services;

public sealed class AuthService : IAuthService
{
    public Task<bool> LoginAsync(string username, string password)
    {
        var valid = !string.IsNullOrWhiteSpace(username) &&
                    (password == "admin" || password == "123456");
        return Task.FromResult(valid);
    }
}
