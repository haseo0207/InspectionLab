using InspectionLab.Core.Inspection;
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

    private PadReference? _reference;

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
            using Mat binary = BinarizeSource(threshold, blurSize);
            return binary.ToPixelBuffer();
        }
    }

    public PadReference RegisterReference(byte threshold, int blurSize)
    {
        lock (_lock)
        {
            using Mat binary = BinarizeSource(threshold, blurSize);
            using BlobMap blobs = BlobMap.Find(binary);
            PadReference reference = PadReference.From(blobs);
            if (reference.Pads.Count == 0)
            {
                // 기준이 비어 있으면 어떤 이미지든 OK가 되므로 받지 않는다.
                throw new InvalidOperationException("패드를 찾지 못했습니다.");
            }

            _reference = reference;
            return reference;
        }
    }

    public InspectionResult Inspect(byte threshold, int blurSize, double sizeTolerance)
    {
        lock (_lock)
        {
            if (_reference is null)
            {
                throw new InvalidOperationException("먼저 기준을 등록해야 합니다.");
            }

            using Mat binary = BinarizeSource(threshold, blurSize);
            if (binary.Cols != _reference.Width || binary.Rows != _reference.Height)
            {
                throw new InvalidOperationException("이미지 크기가 기준과 다릅니다.");
            }

            // 검사를 늘리려면 IInspector를 구현한 클래스를 이 목록에 더한다.
            IInspector[] inspectors = [new PadPresenceInspector(), new PadBridgeInspector(), new PadSizeInspector(sizeTolerance)];
            using BlobMap blobs = BlobMap.Find(binary);
            return new InspectionResult([.. inspectors.SelectMany(inspector => inspector.Inspect(blobs, _reference))]);
        }
    }

    public void Dispose()
    {
        lock (_lock)
        {
            Release();
        }
    }

    private Mat BinarizeSource(byte threshold, int blurSize)
    {
        if (_source is null)
        {
            throw new InvalidOperationException("먼저 이미지를 열어야 합니다.");
        }

        _gray ??= Binarizer.ToGray(_source);
        return Binarizer.Binarize(_gray, threshold, blurSize);
    }

    private void Release()
    {
        _source?.Dispose();
        _source = null;
        _gray?.Dispose();
        _gray = null;
    }
}
