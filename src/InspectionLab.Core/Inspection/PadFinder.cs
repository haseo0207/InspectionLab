using OpenCvSharp;

namespace InspectionLab.Core.Inspection;

public static class PadFinder
{
    /// <summary>이진화한 이미지에서 이어진 흰 덩어리를 하나씩 패드로 보고 위치를 구한다.</summary>
    public static PadReference Find(Mat binary)
    {
        using Mat labels = new();
        using Mat stats = new();
        using Mat centroids = new();
        int count = Cv2.ConnectedComponentsWithStats(binary, labels, stats, centroids);

        // 0번 덩어리는 배경이라 1번부터 본다.
        List<PadSpec> pads = [];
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
            pads.Add(new PadSpec(label, center, area));
        }

        return new PadReference(binary.Cols, binary.Rows, pads);
    }
}
