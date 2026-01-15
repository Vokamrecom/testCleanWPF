using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TestCleanWpf.Services;

namespace TestCleanWpf.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private ViewModelBase? _currentViewModel;

    [ObservableProperty]
    private bool isView1Selected = true;

    public MainViewModel(
        IAuthService authService,
        AuthViewModel authViewModel,
        View1ViewModel view1ViewModel,
        View2ViewModel view2ViewModel)
    {
        _authService = authService;
        AuthViewModel = authViewModel;
        View1ViewModel = view1ViewModel;
        View2ViewModel = view2ViewModel;
        
        CurrentViewModel = View1ViewModel;
        
        _authService.AuthStateChanged += OnAuthStateChanged;
    }

    public ViewModelBase? CurrentViewModel
    {
        get => _currentViewModel;
        set => SetProperty(ref _currentViewModel, value);
    }

    public AuthViewModel AuthViewModel { get; }
    public View1ViewModel View1ViewModel { get; }
    public View2ViewModel View2ViewModel { get; }

    [RelayCommand]
    private void NavigateToView1()
    {
        IsView1Selected = true;
        CurrentViewModel = View1ViewModel;
    }

    [RelayCommand]
    private void NavigateToView2()
    {
        IsView1Selected = false;
        CurrentViewModel = View2ViewModel;
    }

    private void OnAuthStateChanged(object? sender, Models.AuthState authState)
    {
        // Обновляем дочерние ViewModels при изменении состояния авторизации
        View1ViewModel.OnAuthStateChanged(sender, authState);
    }
}
