using InspectionLab.Core.Inspection;

namespace InspectionLab.Core.Imaging;

/// <summary>화면이 Core에 이미지 작업을 맡기는 창구. 연 이미지의 원본과 검사 기준을 보관한다.</summary>
public interface IImageSession
{
    /// <summary>파일을 읽어 원본을 바꾸고 픽셀을 돌려준다. 실패하면 이전 원본을 유지한다.</summary>
    /// <exception cref="IOException">파일이 없거나 이미지로 읽을 수 없을 때.</exception>
    PixelBuffer Open(string path);

    /// <summary>원본을 흐리게 한 뒤 threshold보다 밝으면 255, 아니면 0으로 바꾼 결과를 돌려준다. 원본은 바뀌지 않는다.</summary>
    /// <param name="blurSize">블러 크기. 홀수이고, 1이면 블러를 하지 않는다.</param>
    /// <exception cref="InvalidOperationException">연 이미지가 없을 때.</exception>
    PixelBuffer Binarize(byte threshold, int blurSize);

    /// <summary>지금 연 이미지를 정상으로 보고, 찾은 패드를 검사 기준으로 삼는다. 다른 이미지를 열어도 기준은 유지된다.</summary>
    /// <exception cref="InvalidOperationException">연 이미지가 없거나 패드를 찾지 못했을 때. 이전 기준을 유지한다.</exception>
    PadReference RegisterReference(byte threshold, int blurSize);

    /// <summary>지금 연 이미지를 기준과 비교한다.</summary>
    /// <param name="sizeTolerance">패드 크기에 허용하는 차이의 비율. 0.2면 ±20%다.</param>
    /// <exception cref="InvalidOperationException">이미지나 기준이 없거나, 이미지 크기가 기준과 다를 때.</exception>
    InspectionResult Inspect(byte threshold, int blurSize, double sizeTolerance);
}
