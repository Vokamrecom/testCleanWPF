using CommunityToolkit.Mvvm.ComponentModel;
using TestCleanWpf.Models;
using TestCleanWpf.Services;

namespace TestCleanWpf.ViewModels;

public partial class View1ViewModel : ViewModelBase
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private bool isAuthenticated;

    [ObservableProperty]
    private long userId;

    [ObservableProperty]
    private string firstName = string.Empty;

    [ObservableProperty]
    private string lastName = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    public View1ViewModel(IAuthService authService)
    {
        _authService = authService;
        _authService.AuthStateChanged += OnAuthStateChanged;
        OnAuthStateChanged(this, _authService.CurrentAuthState);
    }

    public void OnAuthStateChanged(object? sender, AuthState authState)
    {
        IsAuthenticated = authState.IsAuthenticated;
        
        if (authState.IsAuthenticated && authState.CurrentUser != null)
        {
            var user = authState.CurrentUser;
            UserId = user.Id;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Email = user.Email;
            Phone = user.Phone;
        }
        else
        {
            UserId = 0;
            FirstName = string.Empty;
            LastName = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
        }
    }
}
