namespace RPGHub.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddSingleton<ApiClient>();
        builder.Services.AddSingleton<MainPage>();
        return builder.Build();
    }
}
