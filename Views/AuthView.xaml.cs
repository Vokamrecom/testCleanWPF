using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using TestCleanWpf.ViewModels;

namespace TestCleanWpf.Views;

public partial class AuthView : UserControl
{
    public AuthView()
    {
        InitializeComponent();
        this.DataContextChanged += AuthView_DataContextChanged;
    }

    private void AuthView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is AuthViewModel oldViewModel)
        {
            oldViewModel.PropertyChanged -= ViewModel_PropertyChanged;
        }

        if (e.NewValue is AuthViewModel newViewModel)
        {
            newViewModel.PropertyChanged += ViewModel_PropertyChanged;
        }
    }

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AuthViewModel.IsAuthenticated))
        {
            if (sender is AuthViewModel viewModel && !viewModel.IsAuthenticated)
            {
                // Очищаем поле пароля при разлогинивании
                PasswordBox.Password = string.Empty;
            }
        }
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is AuthViewModel viewModel && sender is PasswordBox passwordBox)
        {
            viewModel.Password = passwordBox.Password;
        }
    }

    private void RegistrationButton_Click(object sender, RoutedEventArgs e)
    {
        var registrationWindow = App.ServiceProvider.GetRequiredService<RegistrationView>();
        registrationWindow.Owner = Window.GetWindow(this);
        registrationWindow.ShowDialog();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {

    }
}
