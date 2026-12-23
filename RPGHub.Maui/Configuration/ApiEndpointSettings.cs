using System.Text.Json;

namespace RPGHub.Maui.Configuration;

public sealed class ApiEndpointSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string AndroidEmulatorUrl { get; set; } = string.Empty;

    public static ApiEndpointSettings Load()
    {
        const string resourceName = "RPGHub.Maui.ApiEndpoints.json";
        using Stream? stream = typeof(ApiEndpointSettings).Assembly.GetManifestResourceStream(resourceName);

        if (stream == null)
            throw new InvalidOperationException("No se encontró la configuración de la API.");

        ApiEndpointSettings? settings = JsonSerializer.Deserialize<ApiEndpointSettings>(stream);
        if (settings == null)
            throw new InvalidOperationException("La configuración de la API no es válida.");

        return settings;
    }

    public string GetAddress()
    {
        if (DeviceInfo.Platform == DevicePlatform.Android &&
            DeviceInfo.DeviceType == DeviceType.Virtual &&
            !string.IsNullOrWhiteSpace(AndroidEmulatorUrl))
        {
            return AndroidEmulatorUrl;
        }

        return BaseUrl;
    }
}
