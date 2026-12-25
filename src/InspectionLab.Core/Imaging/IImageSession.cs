namespace InspectionLab.Core.Imaging;

/// <summary>화면이 Core에 이미지 작업을 맡기는 창구.</summary>
public interface IImageSession
{
    /// <summary>파일을 읽어 픽셀을 돌려준다.</summary>
    /// <exception cref="IOException">파일이 없거나 이미지로 읽을 수 없을 때.</exception>
    PixelBuffer Open(string path);
}
