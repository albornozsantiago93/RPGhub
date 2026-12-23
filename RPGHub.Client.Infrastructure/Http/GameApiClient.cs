using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using RPGHub.Client.Application.Interfaces;
using RPGHub.Client.Application.Models;

namespace RPGHub.Client.Infrastructure.Http;

public sealed class GameApiClient : IAuthenticationGateway, ICharacterGateway, IGameSessionGateway
{
    private readonly HttpClient _httpClient;
    private Uri? _endpoint;
    private string? _token;

    public GameApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task LoginAsync(string address, string username, string password)
    {
        Logout();
        var endpoint = CreateEndpoint(address);

        using var response = await _httpClient.PostAsJsonAsync(
            new Uri(endpoint, "Security/authenticate"),
            new LoginRequest(username, password));

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            throw new InvalidOperationException("Usuario o contraseña incorrectos.");

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

        if (string.IsNullOrWhiteSpace(result?.Token))
            throw new InvalidOperationException("La API no devolvió un token.");

        _endpoint = endpoint;
        _token = result.Token;
    }

    public async Task<IReadOnlyList<CharacterSummary>> GetMyCharactersAsync()
    {
        return await GetAsync<List<CharacterSummary>>("Character/mine") ?? [];
    }

    public async Task<CharacterSummary> GetCharacterByIdAsync(Guid id)
    {
        return await GetAsync<CharacterSummary>($"Character/{id}")
            ?? throw new InvalidOperationException("No se encontró el personaje.");
    }

    public async Task<IReadOnlyList<GameSessionSummary>> GetGameSessionsAsync()
    {
        return await GetAsync<List<GameSessionSummary>>("GameSession") ?? [];
    }

    private async Task<T?> GetAsync<T>(string path)
    {
        if (_endpoint is null || _token is null)
            throw new InvalidOperationException("Inicia sesión primero.");

        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(_endpoint, path));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        request.Headers.Add("LANG", "ES");

        using var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public void Logout()
    {
        _token = null;
        _endpoint = null;
    }

    private static Uri CreateEndpoint(string address)
    {
        if (!Uri.TryCreate(address.Trim().TrimEnd('/') + "/", UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && !(uri.Scheme == Uri.UriSchemeHttp && IsLocal(uri))))
        {
            throw new ArgumentException("Introduce una dirección HTTPS válida. HTTP solo está permitido en desarrollo local.");
        }

        return uri;
    }

    private static bool IsLocal(Uri uri)
    {
        return uri.IsLoopback || uri.Host == "10.0.2.2";
    }

    private sealed record LoginRequest(string Username, string Password);
    private sealed record LoginResponse(string Token);
}
