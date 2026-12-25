using System.IO;
using System.Windows.Media.Imaging;

namespace InspectionLab.App.Services;

public interface IImageService
{
    /// <summary>파일을 백그라운드에서 읽어 화면에 바로 표시할 수 있는 이미지로 돌려준다.</summary>
    /// <exception cref="IOException">파일이 없거나 이미지로 읽을 수 없을 때.</exception>
    Task<BitmapSource> OpenAsync(string path);
}
