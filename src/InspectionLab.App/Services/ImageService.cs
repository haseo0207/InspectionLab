using System.Windows.Media;
using System.Windows.Media.Imaging;
using InspectionLab.Core.Imaging;
using InspectionLab.Core.Inspection;

namespace InspectionLab.App.Services;

/// <summary>Core의 PixelBuffer를 WPF 이미지로 바꾼다.</summary>
public sealed class ImageService(IImageSession session) : IImageService
{
    private const double Dpi = 96;

    private readonly IImageSession _session = session;

    public Task<BitmapSource> OpenAsync(string path) => Task.Run(() => ToBitmapSource(_session.Open(path)));

    public Task<BitmapSource> BinarizeAsync(byte threshold, int blurSize) =>
        Task.Run(() => ToBitmapSource(_session.Binarize(threshold, blurSize)));

    public Task<PadReference> RegisterReferenceAsync(byte threshold, int blurSize) =>
        Task.Run(() => _session.RegisterReference(threshold, blurSize));

    public Task<InspectionResult> InspectAsync(byte threshold, int blurSize, double sizeTolerance) =>
        Task.Run(() => _session.Inspect(threshold, blurSize, sizeTolerance));

    private static BitmapSource ToBitmapSource(PixelBuffer buffer)
    {
        PixelFormat format = buffer.Channels switch
        {
            1 => PixelFormats.Gray8,
            3 => PixelFormats.Bgr24,
            _ => throw new NotSupportedException($"표시할 수 없는 채널 수입니다: {buffer.Channels}"),
        };
        BitmapSource image = BitmapSource.Create(buffer.Width, buffer.Height, Dpi, Dpi, format, null, buffer.Pixels, buffer.Stride);
        image.Freeze();
        
        return image;
    }
}
