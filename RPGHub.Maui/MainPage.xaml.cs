using RPGHub.Maui.ViewModels;

namespace RPGHub.Maui;

public partial class MainPage : ContentPage
{
    public MainPage(MainPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
