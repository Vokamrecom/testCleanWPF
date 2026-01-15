using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TestCleanWpf.Services;
using TestCleanWpf.ViewModels;
using TestCleanWpf.Views;

namespace TestCleanWpf;

public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;

    private void OnStartup(object sender, StartupEventArgs e)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        ServiceProvider = services.BuildServiceProvider();

        var mainWindow = ServiceProvider.GetRequiredService<MainView>();
        mainWindow.Show();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // HTTP Client для ApiService (регистрирует IApiService как Transient с настроенным HttpClient)
        services.AddHttpClient<IApiService, ApiService>(client =>
        {
            client.BaseAddress = new Uri("https://petstore.swagger.io/v2");
        });

        // Services
        services.AddSingleton<IAuthService, AuthService>();

        // ViewModels
        services.AddTransient<AuthViewModel>();
        services.AddTransient<View1ViewModel>();
        services.AddTransient<View2ViewModel>();
        services.AddTransient<RegistrationViewModel>();
        services.AddSingleton<MainViewModel>();

        // Views
        services.AddTransient<MainView>();
        services.AddTransient<RegistrationView>();
    }
}
