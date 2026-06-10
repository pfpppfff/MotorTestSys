using System.Threading.Tasks;

namespace MotorTestSys.Services;

public interface IAuthService
{
    Task<bool> LoginAsync(string username, string password);
}
