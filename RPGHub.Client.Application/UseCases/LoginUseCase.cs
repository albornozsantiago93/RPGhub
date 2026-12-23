using RPGHub.Client.Application.Interfaces;

namespace RPGHub.Client.Application.UseCases;

public sealed class LoginUseCase
{
    private readonly IAuthenticationGateway _authentication;

    public LoginUseCase(IAuthenticationGateway authentication)
    {
        _authentication = authentication;
    }

    public Task ExecuteAsync(string address, string username, string password)
    {
        if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Completa la dirección, el correo y la contraseña.");
        }

        return _authentication.LoginAsync(address, username.Trim(), password);
    }

    public void Logout()
    {
        _authentication.Logout();
    }
}
