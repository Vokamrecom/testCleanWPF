using System.Windows;
using TestCleanWpf.ViewModels;

namespace TestCleanWpf.Views;

public partial class MainView : Window
{
    public MainView(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
