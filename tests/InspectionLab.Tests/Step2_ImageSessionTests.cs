using InspectionLab.Core.Imaging;
using OpenCvSharp;

namespace InspectionLab.Tests;

[Trait("Step", "2")]
public sealed class Step2_ImageSessionTests
{
    // 기준값을 바꿔도 항상 원본에서 계산한다.
    [Fact]
    public void Binarize_ThresholdChanged_RecalculatesFromOriginal()
    {
        using ImageSession session = new(new FakeLoader(brightness: 100));
        session.Open("a.png");

        Assert.All(session.Binarize(150, blurSize: 1).Pixels, value => Assert.Equal(0, value));
        Assert.All(session.Binarize(50, blurSize: 1).Pixels, value => Assert.Equal(255, value));
    }

    // 새 이미지를 열면 이전 원본을 해제한다.
    [Fact]
    public void Open_SecondImage_DisposesPreviousSource()
    {
        FakeLoader loader = new(brightness: 100);
        using ImageSession session = new(loader);

        session.Open("a.png");
        session.Open("b.png");

        Assert.Equal([true, false], loader.Loaded.Select(image => image.IsDisposed));
    }

    // 새 이미지를 열면 이전 회색 이미지를 쓰지 않고 새 이미지로 계산한다.
    [Fact]
    public void Binarize_AfterOpeningNewImage_UsesNewImage()
    {
        FakeLoader loader = new(brightness: 100);
        using ImageSession session = new(loader);
        session.Open("a.png");
        Assert.All(session.Binarize(150, blurSize: 1).Pixels, value => Assert.Equal(0, value));

        loader.Brightness = 200;
        session.Open("b.png");

        Assert.All(session.Binarize(150, blurSize: 1).Pixels, value => Assert.Equal(255, value));
    }

    // 열기에 실패하면 이전 원본을 유지한다.
    [Fact]
    public void Open_LoadFails_KeepsPreviousSource()
    {
        using ImageSession session = new(new FakeLoader(brightness: 100));
        session.Open("a.png");

        Assert.Throws<IOException>(() => session.Open("bad.png"));

        Assert.All(session.Binarize(50, blurSize: 1).Pixels, value => Assert.Equal(255, value));
    }

    // 세션을 해제하면 원본도 해제한다.
    [Fact]
    public void Dispose_ImageOpened_DisposesSource()
    {
        FakeLoader loader = new(brightness: 100);
        ImageSession session = new(loader);
        session.Open("a.png");

        session.Dispose();

        Assert.True(Assert.Single(loader.Loaded).IsDisposed);
    }

    // 연 이미지가 없으면 이진화할 수 없다.
    [Fact]
    public void Binarize_NoImage_ThrowsInvalidOperationException()
    {
        using ImageSession session = new(new FakeLoader(brightness: 100));

        Assert.Throws<InvalidOperationException>(() => session.Binarize(128, blurSize: 1));
    }

    private sealed class FakeLoader(byte brightness) : IImageLoader
    {
        public byte Brightness { get; set; } = brightness;
        public List<Mat> Loaded { get; } = [];

        public Mat Load(string path)
        {
            if (path == "bad.png")
            {
                throw new IOException("읽을 수 없음");
            }

            Mat image = new(4, 5, MatType.CV_8UC3, Scalar.All(Brightness));
            Loaded.Add(image);
            return image;
        }
    }
}
