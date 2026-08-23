using SkiaSharp;
using DedMorozFinder.Models;

namespace DedMorozFinder.Views.Drawables;

public class BoundingBoxDrawable : IDrawable
{
    public byte[]? ImageBytes { get; set; }
    public IReadOnlyList<DetectionResult> Detections { get; set; } = Array.Empty<DetectionResult>();

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (ImageBytes == null || Detections.Count == 0)
            return;

        // 1. Получаем реальные размеры исходной картинки с учетом EXIF
        using var codec = SKCodec.Create(new MemoryStream(ImageBytes));
        if (codec == null) return;

        bool isRotated = codec.EncodedOrigin == SKEncodedOrigin.RightTop 
                      || codec.EncodedOrigin == SKEncodedOrigin.LeftBottom 
                      || codec.EncodedOrigin == SKEncodedOrigin.LeftTop 
                      || codec.EncodedOrigin == SKEncodedOrigin.RightBottom;

        float imgWidth = isRotated ? codec.Info.Height : codec.Info.Width;
        float imgHeight = isRotated ? codec.Info.Width : codec.Info.Height;

        // 2. Рассчитываем коэффициент масштабирования под размер GraphicsView (AspectFit)
        float scale = Math.Min(dirtyRect.Width / imgWidth, dirtyRect.Height / imgHeight);
        float renderedWidth = imgWidth * scale;
        float renderedHeight = imgHeight * scale;

        // Центрируем внутри контейнера
        float offsetX = (dirtyRect.Width - renderedWidth) / 2f;
        float offsetY = (dirtyRect.Height - renderedHeight) / 2f;

        // 3. Рисуем каждую рамку
        foreach (var det in Detections)
        {
            // Пересчет координат в координаты экрана
            float viewX = offsetX + (det.Box.X * scale);
            float viewY = offsetY + (det.Box.Y * scale);
            float viewW = det.Box.Width * scale;
            float viewH = det.Box.Height * scale;

            // Праздничный новогодний красный цвет рамки
            Color boxColor = Color.FromArgb("#EF233C");
            Color shadowColor = Color.FromArgb("#80D90429");

            // Легкое свечение вокруг рамки
            canvas.StrokeColor = shadowColor;
            canvas.StrokeSize = 6;
            canvas.DrawRoundedRectangle(viewX - 1, viewY - 1, viewW + 2, viewH + 2, 8);

            // Основная четкая рамка
            canvas.StrokeColor = boxColor;
            canvas.StrokeSize = 3;
            canvas.DrawRoundedRectangle(viewX, viewY, viewW, viewH, 8);

            // Текст бейджа
            string labelText = $"🎅 Дед Мороз {(det.Confidence * 100):0}%";
            float textWidth = labelText.Length * 7.5f + 20f;
            float textHeight = 26f;
            float badgeY = viewY >= textHeight + 4 ? viewY - textHeight - 4 : viewY + 4;

            // Фон бейджа с золотистым оттенком и скруглением
            canvas.FillColor = Color.FromArgb("#D90429");
            canvas.FillRoundedRectangle(viewX, badgeY, textWidth, textHeight, 6);

            // Тонкая золотая окантовка бейджа
            canvas.StrokeColor = Color.FromArgb("#FFD166");
            canvas.StrokeSize = 1.2f;
            canvas.DrawRoundedRectangle(viewX, badgeY, textWidth, textHeight, 6);

            // Текст метки
            canvas.FontColor = Colors.White;
            canvas.FontSize = 12;
            canvas.DrawString(labelText, viewX + textWidth / 2f, badgeY + textHeight / 2f + 4, HorizontalAlignment.Center);
        }
    }
}