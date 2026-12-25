using System.IO;
using System.Windows.Media.Imaging;
using InspectionLab.Core.Inspection;

namespace InspectionLab.App.Services;

/// <summary>Core의 이미지 작업을 백그라운드에서 하고, 화면에 바로 표시할 수 있는 이미지로 돌려준다.</summary>
public interface IImageService
{
    /// <summary>파일을 읽어 원본을 돌려준다.</summary>
    /// <exception cref="IOException">파일이 없거나 이미지로 읽을 수 없을 때.</exception>
    Task<BitmapSource> OpenAsync(string path);

    /// <summary>연 이미지를 블러한 뒤 threshold 기준으로 이진화한 결과를 돌려준다.</summary>
    Task<BitmapSource> BinarizeAsync(byte threshold, int blurSize);

    /// <summary>연 이미지를 정상으로 보고 검사 기준으로 등록한다.</summary>
    /// <exception cref="InvalidOperationException">패드를 찾지 못했을 때.</exception>
    Task<PadReference> RegisterReferenceAsync(byte threshold, int blurSize);

    /// <summary>연 이미지를 기준과 비교한다.</summary>
    /// <exception cref="InvalidOperationException">이미지 크기가 기준과 다를 때.</exception>
    Task<InspectionResult> InspectAsync(byte threshold, int blurSize, double sizeTolerance);
}
