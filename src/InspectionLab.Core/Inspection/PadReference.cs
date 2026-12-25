namespace InspectionLab.Core.Inspection;

/// <summary>있어야 할 패드 하나.</summary>
public sealed record PadSpec(int Id, PixelPoint Center, PixelRect Area);

/// <summary>정상 이미지에서 얻은 검사 기준.</summary>
/// <param name="Width">기준 이미지의 폭. 검사할 이미지도 크기가 같아야 한다.</param>
/// <param name="Height">기준 이미지의 높이.</param>
public sealed record PadReference(int Width, int Height, IReadOnlyList<PadSpec> Pads);
