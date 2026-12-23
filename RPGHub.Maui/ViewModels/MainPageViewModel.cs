using System.ComponentModel;
using System.Runtime.CompilerServices;
using RPGHub.Client.Application.UseCases;
using RPGHub.Maui.Configuration;
using RPGHub.Maui.Services;

namespace RPGHub.Maui.ViewModels;

public sealed class MainPageViewModel : INotifyPropertyChanged
{
    private readonly LoginUseCase _login;
    private readonly ILobbyNavigation _navigation;
    private readonly IMessageDialog _dialog;
    private readonly string _address;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private bool _isBusy;

    public MainPageViewModel(
        LoginUseCase login,
        ILobbyNavigation navigation,
        IMessageDialog dialog,
        ApiEndpointSettings settings)
    {
        _login = login;
        _navigation = navigation;
        _dialog = dialog;
        _address = settings.GetAddress();
        LoginCommand = new AsyncCommand(LoginAsync, () => !IsBusy);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public AsyncCommand LoginCommand { get; }
    public string Username
    {
        get
        {
            return _username;
        }
        set
        {
            SetProperty(ref _username, value);
        }
    }

    public string Password
    {
        get
        {
            return _password;
        }
        set
        {
            SetProperty(ref _password, value);
        }
    }

    public bool IsBusy
    {
        get
        {
            return _isBusy;
        }
        private set
        {
            SetProperty(ref _isBusy, value);
            LoginCommand.RaiseCanExecuteChanged();
        }
    }

    private async Task LoginAsync()
    {
        IsBusy = true;
        try
        {
            await _login.ExecuteAsync(_address, Username, Password);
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

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
