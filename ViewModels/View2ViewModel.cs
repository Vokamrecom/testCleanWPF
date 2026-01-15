using CommunityToolkit.Mvvm.ComponentModel;

namespace TestCleanWpf.ViewModels;

public partial class View2ViewModel : ViewModelBase
{
    [ObservableProperty]
    private string developerName = "Ермаков Кирилл";

    [ObservableProperty]
    private string developerEmail = "ermakov@example.com";

    [ObservableProperty]
    private string developerPhone = "+375 (29) 123-45-67";

    [ObservableProperty]
    private string developerInfo = "Здесь могла бы быть. Информация =)";
}
