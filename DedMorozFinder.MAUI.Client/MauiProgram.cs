using SkiaSharp.Views.Maui.Controls.Hosting;
using DedMorozFinder.Services.Interfaces;
using DedMorozFinder.Services.Implementations;
using DedMorozFinder.ViewModels;
using DedMorozFinder.Views;

namespace DedMorozFinder;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseSkiaSharp()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Регистрация сервисов инференса
        builder.Services.AddSingleton<IImagePreprocessor, ImagePreprocessor>();
        builder.Services.AddSingleton<IObjectDetector, YoloV8Detector>();
        builder.Services.AddSingleton<MediaService>();

        // Регистрация UI
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();

        return builder.Build();
    }}