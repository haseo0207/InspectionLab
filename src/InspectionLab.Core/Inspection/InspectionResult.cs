namespace InspectionLab.Core.Inspection;

public enum DefectKind
{
    Missing,
    Bridge,
    WrongSize,
}

/// <param name="Area">불량 위치. 이미지 픽셀 좌표다.</param>
public sealed record Defect(DefectKind Kind, PixelRect Area, string Message);

public sealed record InspectionResult(IReadOnlyList<Defect> Defects)
{
    public bool IsOk => Defects.Count == 0;
}
