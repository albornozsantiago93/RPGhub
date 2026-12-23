using RPGHub.Client.Application.Interfaces;
using RPGHub.Client.Application.UseCases;
using RPGHub.Client.Infrastructure.Http;
using RPGHub.Maui.Configuration;
using RPGHub.Maui.Services;
using RPGHub.Maui.ViewModels;

namespace RPGHub.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddSingleton(ApiEndpointSettings.Load());
        builder.Services.AddSingleton(new HttpClient { Timeout = TimeSpan.FromSeconds(30) });
        builder.Services.AddSingleton<GameApiClient>();
        builder.Services.AddSingleton<IAuthenticationGateway>(services => services.GetRequiredService<GameApiClient>());
        builder.Services.AddSingleton<ICharacterGateway>(services => services.GetRequiredService<GameApiClient>());
        builder.Services.AddSingleton<IGameSessionGateway>(services => services.GetRequiredService<GameApiClient>());
        builder.Services.AddSingleton<LoginUseCase>();
        builder.Services.AddSingleton<LoadLobbyUseCase>();
        builder.Services.AddSingleton<ILobbyNavigation, LobbyNavigation>();
        builder.Services.AddSingleton<IMessageDialog, MessageDialog>();
        builder.Services.AddSingleton<MainPageViewModel>();
        builder.Services.AddSingleton<MainPage>();
        builder.Services.AddTransient<LobbyViewModel>();
        builder.Services.AddTransient<LobbyPage>();
        return builder.Build();
    }
}
