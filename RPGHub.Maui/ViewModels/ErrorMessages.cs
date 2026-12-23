using System.Net;
using System.Text.Json;

namespace RPGHub.Maui.ViewModels;

public static class ErrorMessages
{
    public static bool IsExpected(Exception error)
    {
        return error is HttpRequestException or TaskCanceledException or ArgumentException
            or InvalidOperationException or JsonException;
    }

    public static string Describe(Exception error)
    {
        if (error is HttpRequestException { StatusCode: HttpStatusCode.Unauthorized })
            return "La sesión ha caducado. Inicia sesión de nuevo.";

        if (error is HttpRequestException { StatusCode: HttpStatusCode.Forbidden })
            return "No tienes permiso para acceder a estos datos.";

        if (error is HttpRequestException)
            return "No se pudo completar la conexión con la API. Revisa la dirección y el servidor.";

        if (error is TaskCanceledException)
            return "La petición tardó demasiado. Inténtalo de nuevo.";

        if (error is JsonException)
            return "La respuesta de la API tiene un formato inesperado.";

        return error.Message;
    }
}
