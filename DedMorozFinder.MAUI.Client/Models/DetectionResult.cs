namespace DedMorozFinder.Models;

public record DetectionResult(
    string Label,
    float Confidence,
    BoundingBox Box,
    int ClassId
);