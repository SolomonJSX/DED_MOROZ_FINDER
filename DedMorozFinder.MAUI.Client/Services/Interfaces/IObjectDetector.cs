using DedMorozFinder.Models;

namespace DedMorozFinder.Services.Interfaces;

public interface IObjectDetector : IDisposable
{
    Task InitializeAsync();

    Task<(List<DetectionResult> Detections, float MaxScore, string? BestLabel)> DetectAsync(
        byte[] imageBytes, float confidenceThreshold = 0.20f, float iouThreshold = 0.45f);
}