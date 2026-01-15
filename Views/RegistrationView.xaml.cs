using System.Windows;
using System.Windows.Controls;
using TestCleanWpf.ViewModels;

namespace TestCleanWpf.Views;

public partial class RegistrationView : Window
{
    public RegistrationView(RegistrationViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        
        viewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(RegistrationViewModel.IsRegistrationSuccessful) && 
                viewModel.IsRegistrationSuccessful)
            {
                // Закрываем окно после успешной регистрации
                System.Threading.Thread.Sleep(1000); // Небольшая задержка для показа сообщения
                DialogResult = true;
                Close();
            }
        };
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is RegistrationViewModel viewModel && sender is PasswordBox passwordBox)
        {
            viewModel.Password = passwordBox.Password;
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
