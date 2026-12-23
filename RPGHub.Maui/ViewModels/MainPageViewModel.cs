using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using RPGHub.Client.Application.Interfaces;
using RPGHub.Client.Application.Models;

namespace RPGHub.Maui.ViewModels;

public sealed class MainPageViewModel : INotifyPropertyChanged
{
    private readonly IGameApiClient _api;
    private string _address = DeviceInfo.Platform == DevicePlatform.Android
        ? "http://10.0.2.2:5110"
        : "http://localhost:5110";
    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _status = string.Empty;
    private bool _isBusy;
    private bool _isAuthenticated;

    public MainPageViewModel(IGameApiClient api)
    {
        _api = api;
        LoginCommand = new AsyncCommand(LoginAsync, () => !IsBusy && !IsAuthenticated);
        RefreshCommand = new AsyncCommand(LoadCharactersAsync, () => !IsBusy && IsAuthenticated);
        DemoCommand = new AsyncCommand(ShowDemoAsync, () => !IsBusy && !IsAuthenticated);
        LogoutCommand = new AsyncCommand(LogoutAsync, () => !IsBusy && IsAuthenticated);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<CharacterSummary> Characters { get; } = [];
    public AsyncCommand LoginCommand { get; }
    public AsyncCommand RefreshCommand { get; }
    public AsyncCommand DemoCommand { get; }
    public AsyncCommand LogoutCommand { get; }

    public string Address { get => _address; set => SetProperty(ref _address, value); }
    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public string Status { get => _status; private set => SetProperty(ref _status, value); }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            SetProperty(ref _isBusy, value);
            UpdateCommands();
        }
    }

    public bool IsAuthenticated
    {
        get => _isAuthenticated;
        private set
        {
            SetProperty(ref _isAuthenticated, value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowLogin)));
            UpdateCommands();
        }
    }

    public bool ShowLogin => !IsAuthenticated;

    private async Task LoginAsync()
    {
        await RunAsync(async () =>
        {
            await _api.LoginAsync(Address, Username, Password);
            Password = string.Empty;
            IsAuthenticated = true;
            Status = "Sesión iniciada.";
            await LoadCharactersCoreAsync();
        });
    }

    private Task LoadCharactersAsync() => RunAsync(LoadCharactersCoreAsync);

    private async Task LoadCharactersCoreAsync()
    {
        var characters = await _api.GetCharactersAsync();
        Characters.Clear();

        foreach (var character in characters)
            Characters.Add(character);

        Status = Characters.Count == 0 ? "No hay personajes." : $"Personajes: {Characters.Count}";
    }

    private Task ShowDemoAsync()
    {
        Characters.Clear();
        Characters.Add(new CharacterSummary(Guid.Empty, "Aria", "Exploradora", "Elfa", 4));
        Characters.Add(new CharacterSummary(Guid.Empty, "Thorin", "Guerrero", "Enano", 6));
        Status = "Demostración local · datos de ejemplo";
        return Task.CompletedTask;
    }

    private Task LogoutAsync()
    {
        _api.Logout();
        Characters.Clear();
        IsAuthenticated = false;
        Status = "Sesión cerrada.";
        return Task.CompletedTask;
    }

    private async Task RunAsync(Func<Task> action)
    {
        IsBusy = true;

        try
        {
            await action();
        }
        catch (HttpRequestException)
        {
            Status = "No se pudo completar la petición. Revisa la URL y el estado de la API.";
        }
        catch (TaskCanceledException)
        {
            Status = "La petición tardó demasiado.";
        }
        catch (ArgumentException ex)
        {
            Status = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            Status = ex.Message;
        }
        catch (System.Text.Json.JsonException)
        {
            Status = "La respuesta de la API no tiene el formato esperado.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void UpdateCommands()
    {
        LoginCommand.RaiseCanExecuteChanged();
        RefreshCommand.RaiseCanExecuteChanged();
        DemoCommand.RaiseCanExecuteChanged();
        LogoutCommand.RaiseCanExecuteChanged();
    }

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
