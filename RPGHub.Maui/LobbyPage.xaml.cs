using RPGHub.Maui.ViewModels;

namespace RPGHub.Maui;

public partial class LobbyPage : ContentPage
{
    private readonly LobbyViewModel _viewModel;

    public LobbyPage(LobbyViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    public Task InitializeAsync(bool isDemo) => _viewModel.InitializeAsync(isDemo);

    protected override bool OnBackButtonPressed() => true;
}
