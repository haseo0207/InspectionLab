namespace InspectionLab.Core.Imaging;

/// <summary>Core와 화면이 주고받는 이미지. 채널당 8비트이고, 3채널은 BGR 순서다.</summary>
/// <param name="Stride">한 줄의 바이트 수. 여분 없이 폭 × 채널이다.</param>
/// <param name="Channels">1은 회색, 3은 BGR.</param>
public sealed record PixelBuffer(byte[] Pixels, int Width, int Height, int Stride, int Channels);
