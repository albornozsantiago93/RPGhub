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

    public async Task InitializeAsync()
    {
        await _viewModel.InitializeAsync();
    }

    protected override bool OnBackButtonPressed()
    {
        return true;
    }
}
