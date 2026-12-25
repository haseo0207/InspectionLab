using System.Runtime.InteropServices;
using OpenCvSharp;

namespace InspectionLab.Core.Imaging;

public static class MatExtensions
{
    /// <summary>픽셀을 복사한다. 반환한 버퍼는 Mat을 해제한 뒤에도 쓸 수 있다.</summary>
    public static PixelBuffer ToPixelBuffer(this Mat image)
    {
        if (image.Depth() != MatType.CV_8U)
        {
            throw new ArgumentException("채널당 8비트 이미지만 변환할 수 있습니다.", nameof(image));
        }

        int stride = image.Cols * image.Channels();
        byte[] pixels = new byte[stride * image.Rows];
        for (int y = 0; y < image.Rows; y++)
        {
            // Mat은 줄 끝에 여분이 있을 수 있어 통째로 복사하지 않고 줄마다 시작 위치를 구한다.
            Marshal.Copy(image.Ptr(y), pixels, y * stride, stride);
        }

        return new PixelBuffer(pixels, image.Cols, image.Rows, stride, image.Channels());
    }
}
