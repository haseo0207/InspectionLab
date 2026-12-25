using OpenCvSharp;

namespace InspectionLab.Core.Imaging;

/// <summary>이미지를 0과 255로 나눈다. 반환한 Mat은 호출자가 Dispose한다.</summary>
public static class Binarizer
{
    public static Mat ToGray(Mat bgr)
    {
        Mat gray = new();
        Cv2.CvtColor(bgr, gray, ColorConversionCodes.BGR2GRAY);
        return gray;
    }

    /// <summary>블러로 잡음을 줄인 뒤 threshold보다 밝으면 255, 아니면 0으로 바꾼다.</summary>
    /// <param name="blurSize">블러에 쓸 주변 픽셀 범위의 한 변. 홀수이고, 1이면 블러를 하지 않는다.</param>
    public static Mat Binarize(Mat gray, byte threshold, int blurSize)
    {
        // 이진화한 뒤에는 잡음도 255가 되어 구분할 수 없으므로 블러를 먼저 한다.
        using Mat blurred = new();
        Cv2.GaussianBlur(gray, blurred, new Size(blurSize, blurSize), 0);

        Mat binary = new();
        Cv2.Threshold(blurred, binary, threshold, 255, ThresholdTypes.Binary);
        return binary;
    }
}
