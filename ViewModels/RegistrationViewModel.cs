using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TestCleanWpf.Models;
using TestCleanWpf.Services;

namespace TestCleanWpf.ViewModels;

public partial class RegistrationViewModel : ViewModelBase
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string firstName = string.Empty;

    [ObservableProperty]
    private string lastName = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isRegistrationSuccessful;

    public RegistrationViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        ErrorMessage = null;
        IsRegistrationSuccessful = false;

        if (string.IsNullOrWhiteSpace(Username) || 
            string.IsNullOrWhiteSpace(Password) ||
            string.IsNullOrWhiteSpace(FirstName) ||
            string.IsNullOrWhiteSpace(LastName) ||
            string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "Заполните все обязательные поля";
            return;
        }

        var request = new RegistrationRequest
        {
            Username = Username,
            Password = Password,
            FirstName = FirstName,
            LastName = LastName,
            Email = Email,
            Phone = Phone
        };

        var success = await _authService.RegisterAsync(request);
        
        if (success)
        {
            IsRegistrationSuccessful = true;
            ErrorMessage = null;
            // Закрытие окна будет обработано в коде представления
        }
        else
        {
            ErrorMessage = "Ошибка регистрации. Возможно, пользователь с таким логином уже существует.";
        }
    }
}
