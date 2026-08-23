using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using DedMorozFinder.Models;
using DedMorozFinder.Services.Implementations;
using DedMorozFinder.Services.Interfaces;

namespace DedMorozFinder.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly IObjectDetector _detector;
    private readonly MediaService _mediaService;

    private byte[]? _currentImageBytes;
    private ImageSource? _imagePreview;
    private bool _isBusy;
    private string _statusMessage = "Загрузите фото для поиска Деда Мороза";
    private long _inferenceTimeMs;

    public ObservableCollection<DetectionResult> Detections { get; } = new();

    public bool HasImage => _currentImageBytes != null && _currentImageBytes.Length > 0;
    public bool IsPlaceholderVisible => !HasImage;

    public byte[]? CurrentImageBytes
    {
        get => _currentImageBytes;
        private set
        {
            if (SetProperty(ref _currentImageBytes, value))
            {
                OnPropertyChanged(nameof(HasImage));
                OnPropertyChanged(nameof(IsPlaceholderVisible));
            }
        }
    }

    public ImageSource? ImagePreview
    {
        get => _imagePreview;
        private set => SetProperty(ref _imagePreview, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public long InferenceTimeMs
    {
        get => _inferenceTimeMs;
        set => SetProperty(ref _inferenceTimeMs, value);
    }

    public ICommand PickImageCommand { get; }
    public ICommand CaptureImageCommand { get; }

    public MainViewModel(IObjectDetector detector, MediaService mediaService)
    {
        _detector = detector;
        _mediaService = mediaService;

        PickImageCommand = new Command(async () => await ProcessPhotoAsync(() => _mediaService.PickPhotoAsync()));
        CaptureImageCommand = new Command(async () => await ProcessPhotoAsync(() => _mediaService.CapturePhotoAsync()));
    }

    public async Task InitializeAsync()
    {
        try
        {
            StatusMessage = "Инициализация нейросети...";
            await _detector.InitializeAsync();
            StatusMessage = "Готов к детекции";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка инициализации: {ex.Message}";
        }
    }

    private async Task ProcessPhotoAsync(Func<Task<byte[]?>> photoSource)
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            StatusMessage = "Получение фото...";

            var bytes = await photoSource();
            if (bytes == null || bytes.Length == 0)
            {
                StatusMessage = "Фото не выбрано";
                return;
            }

            CurrentImageBytes = bytes;
            ImagePreview = ImageSource.FromStream(() => new MemoryStream(bytes));
            Detections.Clear();

            StatusMessage = "Инференс нейросети...";
            var sw = Stopwatch.StartNew();

            var (results, maxScore, bestLabel) = await _detector.DetectAsync(bytes, confidenceThreshold: 0.20f);

            sw.Stop();
            InferenceTimeMs = sw.ElapsedMilliseconds;

            foreach (var item in results)
            {
                Detections.Add(item);
            }

            if (results.Count > 0)
            {
                StatusMessage = results.Count == 1
                    ? $"Дед Мороз найден! (уверенность: {(int)(results[0].Confidence * 100)}%) за {InferenceTimeMs} мс"
                    : $"Найдено Дедов Морозов: {results.Count} за {InferenceTimeMs} мс";
            }
            else
            {
                StatusMessage = $"Дед Мороз не найден (макс. уверенность: {(int)(maxScore * 100)}%) ({InferenceTimeMs} мс)";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}