namespace RPGHub.Maui.Services;

public sealed class MessageDialog : IMessageDialog
{
    public Task ShowErrorAsync(string message)
    {
        return Application.Current!.Windows[0].Page!.DisplayAlert("Error de inicio de sesión", message, "Aceptar");
    }
}
