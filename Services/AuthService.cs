using TestCleanWpf.Models;

namespace TestCleanWpf.Services;

public class AuthService : IAuthService
{
    private readonly IApiService _apiService;
    private AuthState _authState = new();

    public AuthService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public event EventHandler<AuthState>? AuthStateChanged;

    public AuthState CurrentAuthState => _authState;

    public async Task<bool> LoginAsync(string username, string password)
    {
        var token = await _apiService.LoginAsync(username, password);
        
        if (token != null)
        {
            _authState = new AuthState
            {
                IsAuthenticated = true,
                Username = username,
                Token = token
            };
            
            await LoadUserDataAsync();
            OnAuthStateChanged();
            return true;
        }
        
        return false;
    }

    public async Task<bool> RegisterAsync(RegistrationRequest request)
    {
        var success = await _apiService.RegisterAsync(request);
        
        if (success)
        {
            // Автоматическая авторизация после регистрации
            return await LoginAsync(request.Username, request.Password);
        }
        
        return false;
    }

    public async Task LogoutAsync()
    {
        await _apiService.LogoutAsync();
        _authState = new AuthState();
        OnAuthStateChanged();
    }

    public async Task LoadUserDataAsync()
    {
        if (_authState.Username != null)
        {
            var user = await _apiService.GetUserAsync(_authState.Username);
            if (user != null)
            {
                _authState.CurrentUser = user;
                OnAuthStateChanged();
            }
        }
    }

    private void OnAuthStateChanged()
    {
        AuthStateChanged?.Invoke(this, _authState);
    }
}
