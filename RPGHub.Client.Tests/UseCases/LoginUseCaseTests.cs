using RPGHub.Client.Application.Interfaces;
using RPGHub.Client.Application.UseCases;
using Xunit;

namespace RPGHub.Client.Tests.UseCases;

public sealed class LoginUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_EmptyCredentials_DoesNotCallGateway()
    {
        var gateway = new AuthenticationStub();
        var useCase = new LoginUseCase(gateway);

        await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync("http://localhost", "", "password"));
        Assert.False(gateway.WasCalled);
    }

    [Fact]
    public async Task ExecuteAsync_ValidCredentials_TrimsUsername()
    {
        var gateway = new AuthenticationStub();
        var useCase = new LoginUseCase(gateway);

        await useCase.ExecuteAsync("http://localhost", " player@example.com ", "password");

        Assert.Equal("player@example.com", gateway.Username);
    }

    private sealed class AuthenticationStub : IAuthenticationGateway
    {
        public bool WasCalled { get; private set; }
        public string? Username { get; private set; }

        public Task LoginAsync(string address, string username, string password)
        {
            WasCalled = true;
            Username = username;
            return Task.CompletedTask;
        }

        public void Logout() { }
    }
}
