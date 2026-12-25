using OpenCvSharp;

namespace InspectionLab.Tests;

/// <summary>패드가 3행 4열로 놓인 시험 이미지. 배경은 40, 패드는 200이다.</summary>
internal static class PadBoard
{
    public const int PadCount = 12;
    public const int Radius = 10;

    /// <param name="missing">그리지 않을 패드의 번호. 왼쪽 위부터 0번이다.</param>
    public static Mat Create(params int[] missing)
    {
        Mat image = new(160, 200, MatType.CV_8UC3, Scalar.All(40));
        for (int i = 0; i < PadCount; i++)
        {
            if (!missing.Contains(i))
            {
                Cv2.Circle(image, CenterOf(i), Radius, Scalar.All(200), -1);
            }
        }

        return image;
    }

    public static Point CenterOf(int index) => new(40 * ((index % 4) + 1), 40 * ((index / 4) + 1));
}
