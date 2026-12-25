namespace InspectionLab.Core.Inspection;

/// <summary>이미지 왼쪽 위가 (0, 0)인 픽셀 좌표.</summary>
public readonly record struct PixelPoint(int X, int Y);

/// <summary>이미지 픽셀 좌표의 사각형. X, Y는 왼쪽 위 모서리다.</summary>
public readonly record struct PixelRect(int X, int Y, int Width, int Height);
