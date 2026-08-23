using DedMorozFinder.Models;
using DedMorozFinder.Services.Interfaces;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace DedMorozFinder.Services.Implementations;

public class YoloV8Detector : IObjectDetector
{
    private readonly IImagePreprocessor _preprocessor;
    private InferenceSession? _session;

    private readonly string[] _labels = new[]
    {
        "Chimney",
        "Christmastree",
        "Human",
        "Present",
        "Reindeer",
        "Santa-Claus",
        "Sleigh",
        "Snow",
        "bag",
        "chimney",
        "sleigh"
    };


    public YoloV8Detector(IImagePreprocessor preprocessor)
    {
        _preprocessor = preprocessor;
    }

    public Task<(List<DetectionResult> Detections, float MaxScore, string? BestLabel)> DetectAsync(
        byte[] imageBytes, float confidenceThreshold = 0.20f, float iouThreshold = 0.45f)
    {
        if (_session == null)
            throw new InvalidOperationException("Модель не инициализирована. Вызовите InitializeAsync().");

        return Task.Run(() =>
        {
            // 1. Предобработка: формируем [1, 3, 640, 640] с учетом EXIF поворота
            var (tensor, dims) = _preprocessor.Preprocess(imageBytes);

            var inputName = _session.InputMetadata.Keys.First();
            var inputs = new List<NamedOnnxValue>
            {
                NamedOnnxValue.CreateFromTensor(inputName, tensor)
            };

            // 2. Прогон через модель
            using var results = _session.Run(inputs);
            var output = results.First().Value as DenseTensor<float>;
            if (output == null) return (new List<DetectionResult>(), 0f, (string?)null);

            // 3. Парсинг выходного тензора [1, 4 + num_classes, 8400]
            int numClasses = _labels.Length;
            int numAnchors = output.Dimensions[2]; // 8400
            var candidates = new List<DetectionResult>();
            float maxSantaScore = 0f;

            int santaClassId = Array.FindIndex(_labels, l => l.Equals("Santa-Claus", StringComparison.OrdinalIgnoreCase) || l.Equals("ded_moroz", StringComparison.OrdinalIgnoreCase));
            if (santaClassId < 0) santaClassId = 5;

            for (int i = 0; i < numAnchors; i++)
            {
                // Ищем класс с максимальной уверенностью для текущего якоря
                float maxScore = 0f;
                int maxClassId = -1;

                for (int c = 0; c < numClasses; c++)
                {
                    float score = output[0, 4 + c, i];
                    if (score > maxScore)
                    {
                        maxScore = score;
                        maxClassId = c;
                    }
                }

                // Отслеживаем максимальный скор Деда Мороза
                float santaScore = output[0, 4 + santaClassId, i];
                if (santaScore > maxSantaScore)
                {
                    maxSantaScore = santaScore;
                }

                // Оставляем ТОЛЬКО класс Деда Мороза
                if (maxClassId != santaClassId || maxScore < confidenceThreshold)
                    continue;

                // Координаты центра и размеры в пространстве 640x640
                float xCenter = output[0, 0, i];
                float yCenter = output[0, 1, i];
                float width = output[0, 2, i];
                float height = output[0, 3, i];

                // Пересчитываем в реальные координаты оригинальной картинки (снимаем Letterbox)
                float x = (xCenter - width / 2f - dims.PadLeft) / dims.Scale;
                float y = (yCenter - height / 2f - dims.PadTop) / dims.Scale;
                float w = width / dims.Scale;
                float h = height / dims.Scale;

                // Ограничиваем рамку границами оригинальной картинки
                x = Math.Clamp(x, 0, dims.OriginalWidth);
                y = Math.Clamp(y, 0, dims.OriginalHeight);
                w = Math.Clamp(w, 0, dims.OriginalWidth - x);
                h = Math.Clamp(h, 0, dims.OriginalHeight - y);

                candidates.Add(new DetectionResult(
                    "Дед Мороз",
                    maxScore,
                    new BoundingBox(x, y, w, h),
                    santaClassId
                ));
            }

            // 4. Фильтрация дубликатов (Non-Maximum Suppression)
            var finalDetections = ApplyNMS(candidates, iouThreshold);

            return (finalDetections, maxSantaScore, "Дед Мороз");
        });
    }

    public void Dispose()
    {
        _session?.Dispose();
    }

    private List<DetectionResult> ApplyNMS(List<DetectionResult> boxes, float iouThreshold)
    {
        var sorted = boxes.OrderByDescending(b => b.Confidence).ToList();
        var selected = new List<DetectionResult>();

        while (sorted.Count > 0)
        {
            var current = sorted[0];
            selected.Add(current);
            sorted.RemoveAt(0);

            sorted.RemoveAll(next => current.Box.CalculateIoU(next.Box) > iouThreshold);
        }

        return selected;
    }

    public async Task InitializeAsync()
    {
        if (_session != null) return;

        using var modelStream = await FileSystem.OpenAppPackageFileAsync("best.onnx");    
        using var memoryStream = new MemoryStream();
        await modelStream.CopyToAsync(memoryStream);
        var modelBytes = memoryStream.ToArray();

        try
        {
            var sessionOptions = new SessionOptions();
            sessionOptions.AppendExecutionProvider_Nnapi();
            _session = new InferenceSession(modelBytes, sessionOptions);
        }
        catch
        {
            // Фоллбэк на стандартный CPU провайдер (стабильно на всех устройствах)
            var cpuOptions = new SessionOptions();
            _session = new InferenceSession(modelBytes, cpuOptions);
        }
    }
}

