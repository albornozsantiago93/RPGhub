using System.Net;
using System.Net.Http.Json;
using RPGHub.Client.Infrastructure.Http;
using Xunit;

namespace RPGHub.Client.Tests.Http;

public sealed class GameApiClientTests
{
    [Fact]
    public async Task LobbyRequests_UseTokenAndCharacterId()
    {
        var characterId = Guid.NewGuid();
        var requests = new List<(string Path, string? Authorization)>();
        using var http = new HttpClient(new StubHandler(request =>
        {
            requests.Add((request.RequestUri!.AbsolutePath, request.Headers.Authorization?.ToString()));
            object body = request.RequestUri.AbsolutePath switch
            {
                "/Security/authenticate" => new { token = "test-token" },
                "/Character/mine" => new[] { new { id = characterId, name = "Aria", @class = "Ranger", race = "Elf", level = 4 } },
                _ => new { id = characterId, name = "Aria", @class = "Ranger", race = "Elf", level = 4 }
            };
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(body) };
        }));
        var client = new GameApiClient(http);

        await client.LoginAsync("http://localhost:5110", "player", "password");
        var characters = await client.GetMyCharactersAsync();
        var character = await client.GetCharacterByIdAsync(characters[0].Id);

        Assert.Equal(characterId, character.Id);
        Assert.Equal(("/Character/mine", "Bearer test-token"), requests[1]);
        Assert.Equal(($"/Character/{characterId}", "Bearer test-token"), requests[2]);
    }

    [Fact]
    public async Task Logout_PreventsAuthenticatedRequests()
    {
        using var http = new HttpClient(new StubHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new { token = "test-token" }) }));
        var client = new GameApiClient(http);

        await client.LoginAsync("http://localhost:5110", "player", "password");
        client.Logout();

        await Assert.ThrowsAsync<InvalidOperationException>(() => client.GetGameSessionsAsync());
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(respond(request));
        }
    }
}
