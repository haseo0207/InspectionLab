using InspectionLab.Core.Imaging;
using OpenCvSharp;

namespace InspectionLab.Tests;

[Trait("Step", "3")]
public sealed class Step3_BinarizerTests
{
    // 블러를 하지 않으면 for문으로 계산한 결과와 같다.
    [Theory]
    [InlineData(0)]
    [InlineData(128)]
    [InlineData(255)]
    public void Binarize_WithoutBlur_MatchesLoop(byte threshold)
    {
        using Mat gray = new(50, 60, MatType.CV_8UC1);
        Cv2.Randu(gray, Scalar.All(0), Scalar.All(256));
        using Mat expected = PixelOps.ThresholdByLoop(gray, threshold);

        using Mat actual = Binarizer.Binarize(gray, threshold, blurSize: 1);

        Assert.Equal(0, CountDifferent(expected, actual));
    }

    // 블러를 하면 점 잡음이 사라지고 패드는 남는다.
    [Fact]
    public void Binarize_WithBlur_RemovesDotsAndKeepsPad()
    {
        using Mat gray = CreateBoard();
        Cv2.Circle(gray, new Point(30, 30), 18, Scalar.All(200), -1);
        gray.Set(80, 80, (byte)255);

        using Mat withoutBlur = Binarizer.Binarize(gray, 128, blurSize: 1);
        using Mat withBlur = Binarizer.Binarize(gray, 128, blurSize: 5);

        Assert.Equal(255, withoutBlur.At<byte>(80, 80));
        Assert.Equal(0, withBlur.At<byte>(80, 80));
        Assert.Equal(255, withBlur.At<byte>(30, 30));
    }

    // 블러가 너무 크면 가는 붙음까지 사라진다.
    [Fact]
    public void Binarize_TooLargeBlur_LosesThinBridge()
    {
        using Mat gray = CreateBoard();
        Cv2.Rectangle(gray, new Rect(0, 49, 100, 3), Scalar.All(200), -1);

        using Mat smallBlur = Binarizer.Binarize(gray, 128, blurSize: 5);
        using Mat largeBlur = Binarizer.Binarize(gray, 128, blurSize: 15);

        Assert.Equal(255, smallBlur.At<byte>(50, 50));
        Assert.Equal(0, largeBlur.At<byte>(50, 50));
    }

    // 보관 중인 회색 이미지를 바꾸지 않는다.
    [Fact]
    public void Binarize_WithBlur_DoesNotChangeInput()
    {
        using Mat gray = CreateBoard();
        Cv2.Circle(gray, new Point(30, 30), 18, Scalar.All(200), -1);
        using Mat before = gray.Clone();

        using Mat binary = Binarizer.Binarize(gray, 128, blurSize: 5);

        Assert.Equal(0, CountDifferent(before, gray));
    }

    private static Mat CreateBoard() => new(100, 100, MatType.CV_8UC1, Scalar.All(40));

    private static int CountDifferent(Mat a, Mat b)
    {
        using Mat difference = new();
        Cv2.Absdiff(a, b, difference);
        return Cv2.CountNonZero(difference);
    }
}
