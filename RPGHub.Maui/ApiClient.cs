using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace RPGHub.Maui;

public sealed record LoginResponse(string Token);
public sealed record Character(Guid Id, string Name, string Class, string Race, int Level);

public sealed class ApiClient
{
    private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(30) };
    private Uri? endpoint;
    private string? token;

    public async Task LoginAsync(string address, string username, string password)
    {
        Logout();
        if (!Uri.TryCreate(address.TrimEnd('/') + "/", UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && !(uri.Scheme == Uri.UriSchemeHttp && IsLocal(uri))))
            throw new ArgumentException("Introduce una dirección HTTPS válida. HTTP solo está permitido en desarrollo local.");
        using var response = await http.PostAsJsonAsync(new Uri(uri, "Security/authenticate"),
            new { Username = username, Password = password });
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            throw new InvalidOperationException("Usuario o contraseña incorrectos.");
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        if (string.IsNullOrWhiteSpace(result?.Token))
            throw new InvalidOperationException("La API no devolvió un token.");
        endpoint = uri;
        token = result.Token;
    }

    private static bool IsLocal(Uri uri) => uri.IsLoopback || uri.Host == "10.0.2.2";

    public async Task<List<Character>> GetCharactersAsync()
    {
        if (endpoint is null || token is null) throw new InvalidOperationException("Inicia sesión primero.");
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(endpoint, "Character"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Add("LANG", "ES");
        using var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<Character>>() ?? [];
    }

    public void Logout() { token = null; endpoint = null; }
}
