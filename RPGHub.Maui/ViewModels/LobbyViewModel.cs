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
        get
        {
            return _selectedCharacter;
        }
        set
        {
            SetProperty(ref _selectedCharacter, value);
            ViewCharacterCommand.RaiseCanExecuteChanged();
        }
    }

    public string CharacterInformation
    {
        get
        {
            return _characterInformation;
        }
        private set
        {
            SetProperty(ref _characterInformation, value);
        }
    }

    public string Status
    {
        get
        {
            return _status;
        }
        private set
        {
            SetProperty(ref _status, value);
        }
    }

    public bool HasMultipleCharacters
    {
        get
        {
            return _hasMultipleCharacters;
        }
        private set
        {
            SetProperty(ref _hasMultipleCharacters, value);
        }
    }

    public bool HasSessions
    {
        get
        {
            return _hasSessions;
        }
        private set
        {
            SetProperty(ref _hasSessions, value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasNoSessions)));
        }
    }

    public bool HasNoSessions
    {
        get
        {
            return !HasSessions;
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
            RefreshCommand.RaiseCanExecuteChanged();
            ViewCharacterCommand.RaiseCanExecuteChanged();
            LogoutCommand.RaiseCanExecuteChanged();
        }
    }

    public async Task InitializeAsync()
    {
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        await RunAsync(async () =>
        {
            LobbyData data = await _lobby.ExecuteAsync();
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
            Status = string.Empty;

            if (SelectedCharacter != null)
                await LoadCharacterCoreAsync(SelectedCharacter.Id);
        });
    }

    private async Task ViewCharacterAsync()
    {
        await RunAsync(async () =>
        {
            if (SelectedCharacter != null)
                await LoadCharacterCoreAsync(SelectedCharacter.Id);
        });
    }

    private async Task LoadCharacterCoreAsync(Guid id)
    {
        CharacterSummary character = await _lobby.GetCharacterAsync(id);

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

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
