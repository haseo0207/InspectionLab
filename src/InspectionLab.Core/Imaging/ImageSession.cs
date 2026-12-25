using OpenCvSharp;

namespace InspectionLab.Core.Imaging;

public sealed class ImageSession(IImageLoader loader) : IImageSession
{
    private readonly IImageLoader _loader = loader;

    public PixelBuffer Open(string path)
    {
        using Mat image = _loader.Load(path);
        return image.ToPixelBuffer();
    }
}
