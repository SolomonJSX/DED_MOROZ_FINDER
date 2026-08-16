
namespace DedMorozFinder.Models;

public record ImageDimensions(
    int OriginalWidth,
    int OriginalHeight,
    int TargetWidth,
    int TargetHeight,
    float Scale,
    float PadLeft,
    float PadTop
);