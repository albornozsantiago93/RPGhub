using System.Net;
using System.Text.Json;

namespace RPGHub.Maui.ViewModels;

public static class ErrorMessages
{
    public static bool IsExpected(Exception error) =>
        error is HttpRequestException or TaskCanceledException or ArgumentException or
            InvalidOperationException or JsonException;

    public static string Describe(Exception error) => error switch
    {
        HttpRequestException { StatusCode: HttpStatusCode.Unauthorized } => "La sesión ha caducado. Inicia sesión de nuevo.",
        HttpRequestException { StatusCode: HttpStatusCode.Forbidden } => "No tienes permiso para acceder a estos datos.",
        HttpRequestException => "No se pudo completar la conexión con la API. Revisa la dirección y el servidor.",
        TaskCanceledException => "La petición tardó demasiado. Inténtalo de nuevo.",
        JsonException => "La respuesta de la API tiene un formato inesperado.",
        _ => error.Message
    };
}
