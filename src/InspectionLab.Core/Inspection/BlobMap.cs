using OpenCvSharp;

namespace InspectionLab.Core.Inspection;

/// <summary>이어진 흰 픽셀을 묶은 덩어리 하나.</summary>
/// <param name="PixelCount">흰 픽셀 수. 덩어리의 넓이다.</param>
public sealed record Blob(int Label, PixelPoint Center, PixelRect Area, int PixelCount);

/// <summary>이진화한 이미지에서 찾은 덩어리들. 어떤 위치가 어느 덩어리에 속하는지 알려 준다.</summary>
public sealed class BlobMap : IDisposable
{
    // 픽셀마다 덩어리 번호가 적힌 이미지. 0은 배경이다.
    private readonly Mat _labels;

    private BlobMap(Mat labels, IReadOnlyList<Blob> blobs)
    {
        _labels = labels;
        Blobs = blobs;
    }

    public int Width => _labels.Cols;

    public int Height => _labels.Rows;

    public IReadOnlyList<Blob> Blobs { get; }

    public static BlobMap Find(Mat binary)
    {
        Mat labels = new();
        using Mat stats = new();
        using Mat centroids = new();
        int count = Cv2.ConnectedComponentsWithStats(binary, labels, stats, centroids);

        // 0번은 배경이라 1번부터 본다.
        List<Blob> blobs = [];
        for (int label = 1; label < count; label++)
        {
            PixelPoint center = new(
                (int)Math.Round(centroids.At<double>(label, 0)),
                (int)Math.Round(centroids.At<double>(label, 1)));
            PixelRect area = new(
                stats.At<int>(label, (int)ConnectedComponentsTypes.Left),
                stats.At<int>(label, (int)ConnectedComponentsTypes.Top),
                stats.At<int>(label, (int)ConnectedComponentsTypes.Width),
                stats.At<int>(label, (int)ConnectedComponentsTypes.Height));
            blobs.Add(new Blob(label, center, area, stats.At<int>(label, (int)ConnectedComponentsTypes.Area)));
        }

        return new BlobMap(labels, blobs);
    }

    /// <summary>이 위치를 덮은 덩어리. 배경이면 null.</summary>
    public Blob? At(PixelPoint point)
    {
        int label = _labels.At<int>(point.Y, point.X);
        return label == 0 ? null : Blobs[label - 1];
    }

    public void Dispose() => _labels.Dispose();
}
