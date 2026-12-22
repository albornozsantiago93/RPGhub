namespace RPGHub.Maui;

public sealed class MainPage : ContentPage
{
    private readonly ApiClient api;
    private readonly Entry address = new() { Placeholder = "URL de la API",
#if ANDROID
        Text = "http://10.0.2.2:5110"
#else
        Text = "http://localhost:5110"
#endif
    };
    private readonly Entry username = new() { Placeholder = "Correo", Keyboard = Keyboard.Email };
    private readonly Entry password = new() { Placeholder = "Contraseña", IsPassword = true };
    private readonly Label status = new();
    private readonly Button login = new() { Text = "Iniciar sesión" };
    private readonly Button refresh = new() { Text = "Cargar personajes", IsVisible = false };
    private readonly Button logout = new() { Text = "Cerrar sesión", IsVisible = false };
    private readonly VerticalStackLayout characters = new() { Spacing = 10 };

    public MainPage(ApiClient api)
    {
        this.api = api;
        Title = "RPGHub";
        BackgroundColor = Color.FromArgb("#172438");
        var title = new Label { Text = "RPGHub", FontSize = 34, TextColor = Color.FromArgb("#D9AD65") };
        Content = new ScrollView { Content = new VerticalStackLayout
        {
            Padding = 24, Spacing = 12,
            Children = { title, address, username, password, login, status, refresh, logout, characters }
        }};
        login.Clicked += async (_, _) => await RunAsync(async () =>
        {
            await api.LoginAsync(address.Text ?? "", username.Text ?? "", password.Text ?? "");
            password.Text = "";
            login.IsVisible = address.IsVisible = username.IsVisible = password.IsVisible = false;
            refresh.IsVisible = logout.IsVisible = true;
            status.Text = "Sesión iniciada.";
            await LoadCharactersAsync();
        });
        refresh.Clicked += async (_, _) => await RunAsync(LoadCharactersAsync);
        logout.Clicked += (_, _) =>
        {
            api.Logout();
            characters.Children.Clear();
            status.Text = "Sesión cerrada.";
            login.IsVisible = address.IsVisible = username.IsVisible = password.IsVisible = true;
            refresh.IsVisible = logout.IsVisible = false;
        };
    }

    private async Task LoadCharactersAsync()
    {
        var items = await api.GetCharactersAsync();
        characters.Children.Clear();
        status.Text = items.Count == 0 ? "No hay personajes." : $"Personajes: {items.Count}";
        foreach (var item in items)
            characters.Children.Add(new Label { Text = $"{item.Name} · {item.Race} · {item.Class} · Nivel {item.Level}",
                TextColor = Colors.White, FontSize = 18 });
    }

    private async Task RunAsync(Func<Task> action)
    {
        IsBusy = true;
        login.IsEnabled = refresh.IsEnabled = logout.IsEnabled = false;
        try { await action(); }
        catch (HttpRequestException) { status.Text = "No se pudo completar la petición. Revisa la URL y el estado de la API."; }
        catch (TaskCanceledException) { status.Text = "La petición tardó demasiado."; }
        catch (ArgumentException ex) { status.Text = ex.Message; }
        catch (InvalidOperationException ex) { status.Text = ex.Message; }
        catch (System.Text.Json.JsonException) { status.Text = "La respuesta de la API no tiene el formato esperado."; }
        finally { IsBusy = false; login.IsEnabled = refresh.IsEnabled = logout.IsEnabled = true; }
    }
}
