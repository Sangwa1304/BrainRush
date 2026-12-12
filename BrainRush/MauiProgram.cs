using BrainRush.Data;
using BrainRush.Services;
using BrainRush.ViewModels;
using Microsoft.Extensions.Logging;

namespace BrainRush;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddSingleton<GameDatabase>();
        builder.Services.AddSingleton<GameService>();
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}