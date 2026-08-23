using DedMorozFinder.Models;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace DedMorozFinder.Services.Interfaces;

public interface IImagePreprocessor
{
    (DenseTensor<float> Tensor, ImageDimensions Dimensions) Preprocess(
        byte[] imageBytes,
        int targetWidth = 640,
        int TargetHeight = 640
    );
}