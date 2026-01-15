using TestCleanWpf.Models;

namespace TestCleanWpf.Services;

public interface IAuthService
{
    event EventHandler<AuthState>? AuthStateChanged;
    AuthState CurrentAuthState { get; }
    Task<bool> LoginAsync(string username, string password);
    Task<bool> RegisterAsync(RegistrationRequest request);
    Task LogoutAsync();
    Task LoadUserDataAsync();
}
