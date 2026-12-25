using InspectionLab.Core.Imaging;
using OpenCvSharp;

namespace InspectionLab.Tests;

[Trait("Step", "1")]
public sealed class Step1_PixelBufferTests
{
    // 색 순서는 BGR 그대로 유지된다.
    [Fact]
    public void ToPixelBuffer_ColorImage_KeepsBgrOrder()
    {
        using Mat image = new(2, 3, MatType.CV_8UC3, new Scalar(10, 20, 200));

        PixelBuffer buffer = image.ToPixelBuffer();

        Assert.Equal((3, 2, 9, 3), (buffer.Width, buffer.Height, buffer.Stride, buffer.Channels));
        Assert.Equal(18, buffer.Pixels.Length);
        Assert.Equal([10, 20, 200], buffer.Pixels[..3]);
    }

    // 부분 Mat은 줄 끝 여분 없이 복사한다.
    [Fact]
    public void ToPixelBuffer_SubMat_CopiesWithoutRowPadding()
    {
        // 부분 Mat은 한 줄의 실제 길이(stride)가 폭보다 크다.
        using Mat image = new(10, 20, MatType.CV_8UC3);
        for (int y = 0; y < image.Rows; y++)
        {
            for (int x = 0; x < image.Cols; x++)
            {
                image.Set(y, x, new Vec3b((byte)x, (byte)y, (byte)(x + y)));
            }
        }

        using Mat part = new(image, new Rect(4, 2, 5, 3));

        PixelBuffer buffer = part.ToPixelBuffer();

        Assert.True(part.Step() > buffer.Stride);
        Assert.Equal(15, buffer.Stride);
        byte[] expected = [.. from y in Enumerable.Range(2, 3)
                              from x in Enumerable.Range(4, 5)
                              from value in new[] { x, y, x + y }
                              select (byte)value];
        Assert.Equal(expected, buffer.Pixels);
    }

    // 회색 이미지는 1채널로 변환된다.
    [Fact]
    public void ToPixelBuffer_GrayImage_HasOneChannel()
    {
        using Mat image = new(2, 3, MatType.CV_8UC1, Scalar.All(0));
        image.Set(1, 2, (byte)77);

        PixelBuffer buffer = image.ToPixelBuffer();

        Assert.Equal((3, 1), (buffer.Stride, buffer.Channels));
        Assert.Equal([0, 0, 0, 0, 0, 77], buffer.Pixels);
    }
}
