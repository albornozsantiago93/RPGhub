using System.ComponentModel;
using System.Runtime.CompilerServices;
using RPGHub.Client.Application.UseCases;
using RPGHub.Maui.Services;

namespace RPGHub.Maui.ViewModels;

public sealed class MainPageViewModel : INotifyPropertyChanged
{
    private readonly LoginUseCase _login;
    private readonly ILobbyNavigation _navigation;
    private readonly IMessageDialog _dialog;
    private string _address = DeviceInfo.Platform == DevicePlatform.Android
        ? "http://10.0.2.2:5110"
        : "http://localhost:5110";
    private string _username = string.Empty;
    private string _password = string.Empty;
    private bool _isBusy;

    public MainPageViewModel(LoginUseCase login, ILobbyNavigation navigation, IMessageDialog dialog)
    {
        _login = login;
        _navigation = navigation;
        _dialog = dialog;
        LoginCommand = new AsyncCommand(LoginAsync, () => !IsBusy);
        DemoCommand = new AsyncCommand(OpenDemoAsync, () => !IsBusy);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public AsyncCommand LoginCommand { get; }
    public AsyncCommand DemoCommand { get; }
    public string Address { get => _address; set => SetProperty(ref _address, value); }
    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            SetProperty(ref _isBusy, value);
            LoginCommand.RaiseCanExecuteChanged();
            DemoCommand.RaiseCanExecuteChanged();
        }
    }

    private async Task LoginAsync()
    {
        IsBusy = true;
        try
        {
            await _login.ExecuteAsync(Address, Username, Password);
            Password = string.Empty;
        }
        catch (Exception error) when (ErrorMessages.IsExpected(error))
        {
            await _dialog.ShowErrorAsync(ErrorMessages.Describe(error));
            return;
        }
        finally
        {
            IsBusy = false;
        }

        await _navigation.OpenLobbyAsync();
    }

    private Task OpenDemoAsync() => _navigation.OpenLobbyAsync(isDemo: true);

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
