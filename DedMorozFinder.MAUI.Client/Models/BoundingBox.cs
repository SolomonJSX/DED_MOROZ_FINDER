namespace DedMorozFinder.Models;

public record BoundingBox(float X, float Y, float Width, float Height)
{
    public float Left => X;
    public float Top => Y;
    public float Right => X + Width;
    public float Bottom => Y + Height;

    /// <summary>
    /// Вычисление Intersection over Union (IoU) для фильтрации дубликатов
    /// </summary>
    public float CalculateIoU(BoundingBox other)
    {
        float xA = Math.Max(Left, other.Left);
        float yA = Math.Max(Top, other.Top);
        float xB = Math.Min(Right, other.Right);
        float yB = Math.Min(Bottom, other.Bottom);

        float interArea = Math.Max(0, xB - xA) * Math.Max(0, yB - yA);
        float boxAArea = Width * Height;
        float boxBArea = other.Width * other.Height;

        float unionArea = boxAArea + boxBArea - interArea;
        return unionArea <= 0 ? 0 : interArea / unionArea;
    }
}