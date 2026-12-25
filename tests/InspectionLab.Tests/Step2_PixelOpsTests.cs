using InspectionLab.Core.Imaging;
using OpenCvSharp;

namespace InspectionLab.Tests;

[Trait("Step", "2")]
public sealed class Step2_PixelOpsTests
{
    // 회색 변환 결과는 OpenCV와 1 이하로 차이 난다.
    [Fact]
    public void ToGrayByLoop_ColorImage_MatchesOpenCvWithinOne()
    {
        using Mat bgr = CreateColorImage();
        using Mat expected = new();
        Cv2.CvtColor(bgr, expected, ColorConversionCodes.BGR2GRAY);

        using Mat actual = PixelOps.ToGrayByLoop(bgr);

        Assert.Equal(MatType.CV_8UC1, actual.Type());
        Assert.True(MaxDifference(expected, actual) <= 1);
    }

    // 이진화 결과는 OpenCV와 완전히 같다.
    [Theory]
    [InlineData(0)]
    [InlineData(128)]
    [InlineData(255)]
    public void ThresholdByLoop_AnyThreshold_MatchesOpenCv(byte threshold)
    {
        // 밝기 0~255가 모두 들어 있어 기준과 똑같은 픽셀도 확인한다.
        using Mat gray = new(4, 256, MatType.CV_8UC1);
        for (int x = 0; x < gray.Cols; x++)
        {
            gray.Col(x).SetTo(Scalar.All(x));
        }

        using Mat expected = new();
        Cv2.Threshold(gray, expected, threshold, 255, ThresholdTypes.Binary);

        using Mat actual = PixelOps.ThresholdByLoop(gray, threshold);

        Assert.Equal(0, MaxDifference(expected, actual));
    }

    // 부분 Mat도 올바르게 처리한다.
    [Fact]
    public void ToGrayByLoop_SubMat_MatchesOpenCvWithinOne()
    {
        // 부분 Mat은 한 줄의 실제 길이(stride)가 폭보다 크다.
        using Mat bgr = CreateColorImage();
        using Mat part = new(bgr, new Rect(7, 3, 21, 11));
        using Mat expected = new();
        Cv2.CvtColor(part, expected, ColorConversionCodes.BGR2GRAY);

        using Mat actual = PixelOps.ToGrayByLoop(part);

        Assert.True(MaxDifference(expected, actual) <= 1);
    }

    private static Mat CreateColorImage()
    {
        Mat image = new(40, 60, MatType.CV_8UC3);
        for (int y = 0; y < image.Rows; y++)
        {
            for (int x = 0; x < image.Cols; x++)
            {
                image.Set(y, x, new Vec3b((byte)(x * 4), (byte)(y * 6), (byte)((x + y) * 2)));
            }
        }

        return image;
    }

    private static double MaxDifference(Mat a, Mat b)
    {
        using Mat difference = new();
        Cv2.Absdiff(a, b, difference);
        Cv2.MinMaxLoc(difference, out double _, out double max);
        return max;
    }
}
