using InspectionLab.Core.Imaging;
using OpenCvSharp;

namespace InspectionLab.Tests;

[Trait("Step", "1")]
public sealed class Step1_ImageLoaderTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("검사-").FullName;

    // 한글 경로의 이미지를 BGR 3채널로 읽는다.
    [Fact]
    public void Load_KoreanPath_ReturnsBgrImage()
    {
        string path = Path.Combine(_folder, "시험 이미지.png");
        using Mat source = new(20, 30, MatType.CV_8UC3, new Scalar(10, 20, 200));
        Assert.True(Cv2.ImEncode(".png", source, out byte[] bytes));
        File.WriteAllBytes(path, bytes);

        using Mat loaded = new OpenCvImageLoader().Load(path);

        Assert.Equal(30, loaded.Cols);
        Assert.Equal(20, loaded.Rows);
        Assert.Equal(MatType.CV_8UC3, loaded.Type());
        Assert.Equal(new Vec3b(10, 20, 200), loaded.At<Vec3b>(5, 5));
    }

    // 이미지가 아닌 파일이면 IOException을 던진다.
    [Fact]
    public void Load_NotAnImage_ThrowsIOException()
    {
        string path = Path.Combine(_folder, "글.png");
        File.WriteAllText(path, "이미지가 아님");

        Assert.ThrowsAny<IOException>(() => new OpenCvImageLoader().Load(path));
    }

    // 빈 파일이면 IOException을 던진다.
    [Fact]
    public void Load_EmptyFile_ThrowsIOException()
    {
        string path = Path.Combine(_folder, "빈 파일.png");
        File.WriteAllBytes(path, []);

        Assert.ThrowsAny<IOException>(() => new OpenCvImageLoader().Load(path));
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);
}
