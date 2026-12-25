namespace InspectionLab.Core.Inspection;

/// <summary>있어야 할 패드 하나.</summary>
/// <param name="PixelCount">패드의 넓이(흰 픽셀 수).</param>
public sealed record PadSpec(PixelPoint Center, PixelRect Area, int PixelCount);

/// <summary>정상 이미지에서 얻은 검사 기준.</summary>
/// <param name="Width">기준 이미지의 폭. 검사할 이미지도 크기가 같아야 한다.</param>
/// <param name="Height">기준 이미지의 높이.</param>
public sealed record PadReference(int Width, int Height, IReadOnlyList<PadSpec> Pads)
{
    /// <summary>찾은 덩어리를 모두 있어야 할 패드로 삼는다.</summary>
    public static PadReference From(BlobMap blobs) =>
        new(blobs.Width, blobs.Height, [.. blobs.Blobs.Select(blob => new PadSpec(blob.Center, blob.Area, blob.PixelCount))]);
}
