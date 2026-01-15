using TestCleanWpf.Models;

namespace TestCleanWpf.Services;

public interface IApiService
{
    Task<string?> LoginAsync(string username, string password);
    Task<bool> LogoutAsync();
    Task<bool> RegisterAsync(RegistrationRequest request);
    Task<User?> GetUserAsync(string username);
}
