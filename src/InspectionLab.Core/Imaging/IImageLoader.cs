using OpenCvSharp;

namespace InspectionLab.Core.Imaging;

public interface IImageLoader
{
    /// <summary>이미지를 BGR 3채널로 읽는다. 호출자가 Dispose한다.</summary>
    /// <exception cref="IOException">파일이 없거나 이미지로 읽을 수 없을 때.</exception>
    Mat Load(string path);
}
