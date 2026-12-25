using OpenCvSharp;

namespace InspectionLab.Core.Imaging;

public sealed class ImageSession(IImageLoader loader) : IImageSession, IDisposable
{
    private readonly IImageLoader _loader = loader;

    // 계산 중인 원본을 다른 스레드가 해제하지 못하게 막는다.
    private readonly Lock _lock = new();
    private Mat? _source;

    // 회색 변환은 기준값과 상관없어 처음 한 번만 하고, 새 이미지를 열 때까지 다시 쓴다.
    private Mat? _gray;

    public PixelBuffer Open(string path)
    {
        // 읽기에 실패하면 여기서 예외가 나므로 이전 원본은 그대로 남는다.
        Mat image = _loader.Load(path);
        lock (_lock)
        {
            Release();
            _source = image;
            return image.ToPixelBuffer();
        }
    }

    public PixelBuffer Binarize(byte threshold, int blurSize)
    {
        lock (_lock)
        {
            if (_source is null)
            {
                throw new InvalidOperationException("먼저 이미지를 열어야 합니다.");
            }

            _gray ??= Binarizer.ToGray(_source);
            using Mat binary = Binarizer.Binarize(_gray, threshold, blurSize);
            return binary.ToPixelBuffer();
        }
    }

    public void Dispose()
    {
        lock (_lock)
        {
            Release();
        }
    }

    private void Release()
    {
        _source?.Dispose();
        _source = null;
        _gray?.Dispose();
        _gray = null;
    }
}
