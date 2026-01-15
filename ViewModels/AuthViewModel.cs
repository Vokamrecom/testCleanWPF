using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TestCleanWpf.Models;
using TestCleanWpf.Services;

namespace TestCleanWpf.ViewModels;

public partial class AuthViewModel : ViewModelBase
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private bool isAuthenticated;

    [ObservableProperty]
    private string? errorMessage;

    public AuthViewModel(IAuthService authService)
    {
        _authService = authService;
        _authService.AuthStateChanged += OnAuthStateChanged;
        IsAuthenticated = _authService.CurrentAuthState.IsAuthenticated;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = null;
        
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите логин и пароль";
            return;
        }

        var success = await _authService.LoginAsync(Username, Password);
        
        if (!success)
        {
            ErrorMessage = "Ошибка авторизации. Проверьте логин и пароль.";
        }
        else
        {
            Password = string.Empty;
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        await _authService.LogoutAsync();
        Username = string.Empty;
        Password = string.Empty;
    }

    private void OnAuthStateChanged(object? sender, AuthState authState)
    {
        IsAuthenticated = authState.IsAuthenticated;
    }
}
