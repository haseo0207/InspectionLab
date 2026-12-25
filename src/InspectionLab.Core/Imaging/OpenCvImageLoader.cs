using OpenCvSharp;

namespace InspectionLab.Core.Imaging;

public sealed class OpenCvImageLoader : IImageLoader
{
    public Mat Load(string path)
    {
        // Cv2.ImRead는 Windows에서 한글 경로를 읽지 못할 수 있어, 파일은 .NET으로 읽고 해석만 OpenCV에 맡긴다.
        byte[] bytes = File.ReadAllBytes(path);
        if (bytes.Length == 0)
        {
            throw new IOException($"빈 파일입니다: {path}");
        }

        Mat image = Cv2.ImDecode(bytes, ImreadModes.Color);
        if (image.Empty())
        {
            // 실패한 Mat은 호출자에게 넘어가지 않으므로 여기서 해제한다.
            image.Dispose();
            throw new IOException($"이미지로 읽을 수 없는 파일입니다: {path}");
        }

        return image;
    }
}
