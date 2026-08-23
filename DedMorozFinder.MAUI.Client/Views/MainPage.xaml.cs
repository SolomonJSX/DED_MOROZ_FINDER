using System.ComponentModel;
using DedMorozFinder.ViewModels;
using DedMorozFinder.Views.Drawables;

namespace DedMorozFinder.Views;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _vm;
    private readonly BoundingBoxDrawable _drawable;
    private bool _hasAnimatedEntrance;

    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;

        _drawable = new BoundingBoxDrawable();
        OverlayCanvas.Drawable = _drawable;

        _vm.PropertyChanged += OnViewModelPropertyChanged;
        _vm.Detections.CollectionChanged += (s, e) =>
        {
            RedrawCanvas();
            if (_vm.Detections.Count > 0)
            {
                TriggerSuccessAnimation();
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_hasAnimatedEntrance)
        {
            _hasAnimatedEntrance = true;
            await PlayEntranceAnimationAsync();
        }

        await _vm.InitializeAsync();
    }

    private async Task PlayEntranceAnimationAsync()
    {
        // Начальные состояния
        HeaderSection.Opacity = 0;
        HeaderSection.TranslationY = -25;

        ImageCardSection.Opacity = 0;
        ImageCardSection.Scale = 0.94;

        StatusSection.Opacity = 0;
        StatusSection.TranslationY = 15;

        ButtonsSection.Opacity = 0;
        ButtonsSection.TranslationY = 25;

        // Каскадная праздничная анимация
        await Task.WhenAll(
            HeaderSection.FadeToAsync(1, 400, Easing.CubicOut),
            HeaderSection.TranslateToAsync(0, 0, 400, Easing.CubicOut)
        );

        await Task.WhenAll(
            ImageCardSection.FadeToAsync(1, 500, Easing.CubicOut),
            ImageCardSection.ScaleToAsync(1.0, 500, Easing.CubicOut)
        );

        await Task.WhenAll(
            StatusSection.FadeToAsync(1, 350, Easing.CubicOut),
            StatusSection.TranslateToAsync(0, 0, 350, Easing.CubicOut),
            ButtonsSection.FadeToAsync(1, 450, Easing.CubicOut),
            ButtonsSection.TranslateToAsync(0, 0, 450, Easing.CubicOut)
        );
    }

    private void TriggerSuccessAnimation()
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            // Праздничная пульсация статуса при обнаружении Деда Мороза
            await StatusSection.ScaleToAsync(1.04, 120, Easing.CubicOut);
            await StatusSection.ScaleToAsync(1.0, 150, Easing.CubicIn);
        });
    }

    private async void OnButtonClicked(object? sender, EventArgs e)
    {
        if (sender is VisualElement button)
        {
            await button.ScaleToAsync(0.92, 70, Easing.CubicOut);
            await button.ScaleToAsync(1.0, 90, Easing.CubicIn);
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.CurrentImageBytes))
        {
            _drawable.ImageBytes = _vm.CurrentImageBytes;
            RedrawCanvas();
        }
    }

    private void RedrawCanvas()
    {
        _drawable.Detections = _vm.Detections.ToList();
        OverlayCanvas.Invalidate();
    }
}