using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using RPGHub.Client.Application.Models;
using RPGHub.Client.Application.UseCases;
using RPGHub.Maui.Services;

namespace RPGHub.Maui.ViewModels;

public sealed class LobbyViewModel : INotifyPropertyChanged
{
    private readonly LoadLobbyUseCase _lobby;
    private readonly LoginUseCase _login;
    private readonly ILobbyNavigation _navigation;
    private CharacterSummary? _selectedCharacter;
    private string _characterInformation = "No tienes personajes disponibles.";
    private string _status = string.Empty;
    private bool _isBusy;
    private bool _hasMultipleCharacters;
    private bool _hasSessions;
    private bool _isDemo;

    public LobbyViewModel(LoadLobbyUseCase lobby, LoginUseCase login, ILobbyNavigation navigation)
    {
        _lobby = lobby;
        _login = login;
        _navigation = navigation;
        RefreshCommand = new AsyncCommand(LoadAsync, () => !IsBusy);
        ViewCharacterCommand = new AsyncCommand(ViewCharacterAsync, () => !IsBusy && SelectedCharacter != null);
        LogoutCommand = new AsyncCommand(LogoutAsync, () => !IsBusy);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<CharacterSummary> Characters { get; } = [];
    public ObservableCollection<GameSessionSummary> Sessions { get; } = [];
    public AsyncCommand RefreshCommand { get; }
    public AsyncCommand ViewCharacterCommand { get; }
    public AsyncCommand LogoutCommand { get; }

    public CharacterSummary? SelectedCharacter
    {
        get => _selectedCharacter;
        set
        {
            SetProperty(ref _selectedCharacter, value);
            ViewCharacterCommand.RaiseCanExecuteChanged();
        }
    }

    public string CharacterInformation
    {
        get => _characterInformation;
        private set => SetProperty(ref _characterInformation, value);
    }

    public string Status
    {
        get => _status;
        private set => SetProperty(ref _status, value);
    }

    public bool HasMultipleCharacters
    {
        get => _hasMultipleCharacters;
        private set => SetProperty(ref _hasMultipleCharacters, value);
    }

    public bool HasSessions
    {
        get => _hasSessions;
        private set
        {
            SetProperty(ref _hasSessions, value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasNoSessions)));
        }
    }

    public bool HasNoSessions => !HasSessions;

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            SetProperty(ref _isBusy, value);
            RefreshCommand.RaiseCanExecuteChanged();
            ViewCharacterCommand.RaiseCanExecuteChanged();
            LogoutCommand.RaiseCanExecuteChanged();
        }
    }

    public Task InitializeAsync(bool isDemo)
    {
        _isDemo = isDemo;
        return LoadAsync();
    }

    private Task LoadAsync() => RunAsync(async () =>
    {
        LobbyData data = _isDemo ? CreateDemoData() : await _lobby.ExecuteAsync();
        Characters.Clear();
        Sessions.Clear();

        foreach (var character in data.Characters)
            Characters.Add(character);
        foreach (var session in data.Sessions)
            Sessions.Add(session);

        HasMultipleCharacters = Characters.Count > 1;
        HasSessions = Sessions.Count > 0;
        SelectedCharacter = Characters.Count == 1 ? Characters[0] : null;
        CharacterInformation = Characters.Count == 0
            ? "No tienes personajes disponibles."
            : "Selecciona un personaje para ver su información.";
        Status = _isDemo ? "Demostración local · datos de ejemplo" : string.Empty;

        if (SelectedCharacter != null)
            await LoadCharacterCoreAsync(SelectedCharacter.Id);
    });

    private Task ViewCharacterAsync() => RunAsync(async () =>
    {
        if (SelectedCharacter != null)
            await LoadCharacterCoreAsync(SelectedCharacter.Id);
    });

    private async Task LoadCharacterCoreAsync(Guid id)
    {
        var character = _isDemo
            ? Characters.First(character => character.Id == id)
            : await _lobby.GetCharacterAsync(id);

        CharacterInformation = string.Join(Environment.NewLine, new[]
        {
            $"Nombre · {character.Name}",
            $"Raza · {character.Race}",
            $"Clase · {character.Class}",
            $"Nivel · {character.Level}",
            $"Descripción · {FormatValue(character.Description)}",
            $"Estadísticas · {FormatValue(character.Stats)}",
            $"Inventario · {FormatValue(character.Inventory)}"
        });
    }

    private async Task LogoutAsync()
    {
        _login.Logout();
        await _navigation.ReturnToLoginAsync();
    }

    private async Task RunAsync(Func<Task> action)
    {
        IsBusy = true;
        try
        {
            await action();
        }
        catch (Exception error) when (ErrorMessages.IsExpected(error))
        {
            Status = ErrorMessages.Describe(error);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static string FormatValue(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "Sin información";

        try
        {
            using var json = JsonDocument.Parse(value);
            return JsonSerializer.Serialize(json.RootElement, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (JsonException)
        {
            return value;
        }
    }

    private static LobbyData CreateDemoData()
    {
        return new LobbyData(
            [new CharacterSummary(Guid.NewGuid(), "Aria", "Ranger", "Elf", 4,
                "Exploradora de los bosques.", "{\"Destreza\": 16}", "Arco y provisiones")],
            [new GameSessionSummary(Guid.NewGuid(), "Las ruinas del norte",
                "Una expedición a un templo olvidado.", null, "Pending")]);
    }

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
