using DedMorozFinder.Models;
using DedMorozFinder.Services.Interfaces;
using Microsoft.ML.OnnxRuntime.Tensors;
using SkiaSharp;

namespace DedMorozFinder.Services.Implementations;

class ImagePreprocessor : IImagePreprocessor
{
    public (DenseTensor<float> Tensor, ImageDimensions Dimensions) Preprocess(byte[] imageBytes, int targetWidth, int targetHeight)
    {
        using var originalBitmap = DecodeAndOrient(imageBytes);

        if (originalBitmap is null)
            throw new ArgumentException("Не удалось декодировать изображение из переданных байтов.");

        int originalWidth = originalBitmap.Width;
        int originalHeight = originalBitmap.Height;

        var scale = Math.Min((float)targetWidth / originalWidth, (float)targetHeight / originalHeight);

        int scaledWidth = (int)(originalWidth * scale);
        int scaledHeight = (int)(originalHeight * scale);

        float padLeft = (targetWidth - scaledWidth) / 2f;
        float padTop = (targetHeight - scaledHeight) / 2f;

        using var letterboxBitmap = new SKBitmap(targetWidth, targetHeight, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(letterboxBitmap);
        canvas.Clear(new SKColor(114, 114, 114));

        var destRect = new SKRect(padLeft, padTop, padLeft + scaledWidth, padTop + scaledHeight);
        var sampling = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);
        canvas.DrawBitmap(originalBitmap, destRect, sampling);
        canvas.Flush();

        var tensor = new DenseTensor<float>(new int[] { 1, 3, targetHeight, targetWidth });

        ReadOnlySpan<SKColor> pixels = letterboxBitmap.Pixels;

        for (int y = 0; y < targetHeight; y++)
        {
            int rowOffset = y * targetWidth;
            
            for (int x = 0; x < targetWidth; x++)
            {
                var color = pixels[rowOffset + x];

                tensor[0, 0, y, x] = color.Red / 255.0f;
                tensor[0, 1, y, x] = color.Green / 255.0f;
                tensor[0, 2, y, x] = color.Blue / 255.0f;
            }
        }

        var dimensions = new ImageDimensions(
            originalWidth,
            originalHeight,
            targetWidth,
            targetHeight,
            scale,
            padLeft,
            padTop
        );

        return (tensor, dimensions);
    }

    private static SKBitmap DecodeAndOrient(byte[] imageBytes)
    {
        using var codec = SKCodec.Create(new MemoryStream(imageBytes));
        if (codec == null)
            return SKBitmap.Decode(imageBytes);

        var origin = codec.EncodedOrigin;
        var info = codec.Info;
        var rawBitmap = SKBitmap.Decode(codec);
        if (rawBitmap == null)
            return SKBitmap.Decode(imageBytes);

        if (origin == SKEncodedOrigin.TopLeft || origin == SKEncodedOrigin.Default)
            return rawBitmap;

        SKBitmap rotated;
        switch (origin)
        {
            case SKEncodedOrigin.RightTop: // 90 deg CW (стандарт для портретных фото Android камеры)
                rotated = new SKBitmap(info.Height, info.Width, info.ColorType, info.AlphaType);
                using (var c = new SKCanvas(rotated))
                {
                    c.Translate(info.Height, 0);
                    c.RotateDegrees(90);
                    c.DrawBitmap(rawBitmap, 0, 0);
                    c.Flush();
                }
                rawBitmap.Dispose();
                return rotated;

            case SKEncodedOrigin.BottomRight: // 180 deg
                rotated = new SKBitmap(info.Width, info.Height, info.ColorType, info.AlphaType);
                using (var c = new SKCanvas(rotated))
                {
                    c.Translate(info.Width, info.Height);
                    c.RotateDegrees(180);
                    c.DrawBitmap(rawBitmap, 0, 0);
                    c.Flush();
                }
                rawBitmap.Dispose();
                return rotated;

            case SKEncodedOrigin.LeftBottom: // 270 deg CW
                rotated = new SKBitmap(info.Height, info.Width, info.ColorType, info.AlphaType);
                using (var c = new SKCanvas(rotated))
                {
                    c.Translate(0, info.Width);
                    c.RotateDegrees(270);
                    c.DrawBitmap(rawBitmap, 0, 0);
                    c.Flush();
                }
                rawBitmap.Dispose();
                return rotated;

            default:
                return rawBitmap;
        }
    }
}