using OpenCvSharp;

namespace InspectionLab.Tests;

/// <summary>for문으로 픽셀을 하나씩 계산한다. OpenCV를 쓰는 Binarizer의 결과를 비교할 기준이다. 반환한 Mat은 호출자가 Dispose한다.</summary>
public static class PixelOps
{
    public static Mat ToGrayByLoop(Mat bgr)
    {
        Mat gray = new(bgr.Rows, bgr.Cols, MatType.CV_8UC1);
        var source = bgr.GetGenericIndexer<Vec3b>();
        var target = gray.GetGenericIndexer<byte>();
        for (int y = 0; y < bgr.Rows; y++)
        {
            for (int x = 0; x < bgr.Cols; x++)
            {
                // 채널은 B, G, R 순서다. 사람 눈이 초록에 가장 민감해 초록의 비중이 가장 크다.
                Vec3b pixel = source[y, x];
                double value = (0.114 * pixel.Item0) + (0.587 * pixel.Item1) + (0.299 * pixel.Item2);
                target[y, x] = (byte)(value + 0.5);
            }
        }

        return gray;
    }

    /// <summary>threshold보다 크면 255, 아니면 0.</summary>
    public static Mat ThresholdByLoop(Mat gray, byte threshold)
    {
        Mat binary = new(gray.Rows, gray.Cols, MatType.CV_8UC1);
        var source = gray.GetGenericIndexer<byte>();
        var target = binary.GetGenericIndexer<byte>();
        for (int y = 0; y < gray.Rows; y++)
        {
            for (int x = 0; x < gray.Cols; x++)
            {
                target[y, x] = source[y, x] > threshold ? (byte)255 : (byte)0;
            }
        }

        return binary;
    }
}
