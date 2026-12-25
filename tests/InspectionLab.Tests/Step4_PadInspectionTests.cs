using InspectionLab.Core.Imaging;
using InspectionLab.Core.Inspection;
using OpenCvSharp;

namespace InspectionLab.Tests;

[Trait("Step", "4")]
public sealed class Step4_PadInspectionTests
{
    private const byte Threshold = 128;
    private const int BlurSize = 5;
    private const double SizeTolerance = 0.2;

    // 정상 이미지에서 모든 패드의 중심과 영역을 찾는다.
    [Fact]
    public void From_NormalBoard_ReturnsEveryPad()
    {
        using Mat binary = Binarize(PadBoard.Create());

        using BlobMap blobs = BlobMap.Find(binary);
        PadReference reference = PadReference.From(blobs);

        Assert.Equal((200, 160), (reference.Width, reference.Height));
        Assert.Equal(PadBoard.PadCount, reference.Pads.Count);
        for (int i = 0; i < PadBoard.PadCount; i++)
        {
            Point expected = PadBoard.CenterOf(i);
            PadSpec pad = Assert.Single(reference.Pads, pad => pad.Center == new PixelPoint(expected.X, expected.Y));
            Assert.InRange(pad.Area.Width, 19, 23);
            Assert.InRange(pad.Area.Height, 19, 23);
        }
    }

    // 정상 이미지는 불량이 없다.
    [Fact]
    public void Inspect_NormalBoard_IsOk()
    {
        using ImageSession session = OpenWithReference(PadBoard.Create());

        Assert.True(session.Inspect(Threshold, BlurSize, SizeTolerance).IsOk);
    }

    // 빠진 패드만 정확한 위치와 함께 알린다.
    [Fact]
    public void Inspect_MissingPads_ReportsOnlyThosePads()
    {
        using ImageSession session = OpenWithReference(PadBoard.Create(missing: [2, 7]));

        InspectionResult result = session.Inspect(Threshold, BlurSize, SizeTolerance);

        Assert.False(result.IsOk);
        Assert.Equal(2, result.Defects.Count);
        foreach (int index in new[] { 2, 7 })
        {
            Point center = PadBoard.CenterOf(index);
            Assert.Single(result.Defects, defect => defect.Kind == DefectKind.Missing && Contains(defect.Area, center));
        }
    }

    // 크거나 작아진 패드를 크기 이상으로 알린다.
    [Theory]
    [InlineData(14)]
    [InlineData(6)]
    public void Inspect_RadiusChanged_ReportsWrongSize(int radius)
    {
        Mat board = PadBoard.Create(missing: 5);
        Cv2.Circle(board, PadBoard.CenterOf(5), radius, Scalar.All(200), -1);
        using ImageSession session = OpenWithReference(board);

        Defect defect = Assert.Single(session.Inspect(Threshold, BlurSize, SizeTolerance).Defects);

        Assert.Equal(DefectKind.WrongSize, defect.Kind);
        Assert.True(Contains(defect.Area, PadBoard.CenterOf(5)));
    }

    // 넓이는 비슷해도 길쭉해진 패드를 크기 이상으로 알린다.
    [Fact]
    public void Inspect_SameAreaButElongated_ReportsWrongSize()
    {
        Mat board = PadBoard.Create(missing: 5);
        Cv2.Ellipse(board, PadBoard.CenterOf(5), new Size(15, 7), 0, 0, 360, Scalar.All(200), -1);
        using Mat binary = Binarize(board.Clone());
        using BlobMap blobs = BlobMap.Find(binary);
        using ImageSession session = OpenWithReference(board);
        PadReference reference = CreateReference();

        // 넓이만 비교했다면 정상으로 볼 만큼 비슷하다.
        Point center = PadBoard.CenterOf(5);
        int actual = blobs.At(new PixelPoint(center.X, center.Y))!.PixelCount;
        int expected = reference.Pads.Single(pad => Contains(pad.Area, center)).PixelCount;
        Assert.InRange(Math.Abs(actual - expected) / (double)expected, 0, SizeTolerance);

        Defect defect = Assert.Single(session.Inspect(Threshold, BlurSize, SizeTolerance).Defects);
        Assert.Equal(DefectKind.WrongSize, defect.Kind);
    }

    // 크기가 달라도 허용치 안이면 정상으로 본다.
    [Fact]
    public void Inspect_WithinTolerance_IsOk()
    {
        Mat board = PadBoard.Create(missing: 5);
        Cv2.Circle(board, PadBoard.CenterOf(5), PadBoard.Radius + 1, Scalar.All(200), -1);
        using ImageSession session = OpenWithReference(board);

        Assert.False(session.Inspect(Threshold, BlurSize, sizeTolerance: 0.05).IsOk);
        Assert.True(session.Inspect(Threshold, BlurSize, sizeTolerance: 0.3).IsOk);
    }

    // 붙은 패드는 크기 이상으로 겹쳐 알리지 않고 붙음 하나로 알린다.
    [Fact]
    public void Inspect_BridgedPads_ReportsOneBridge()
    {
        Mat board = PadBoard.Create();
        Cv2.Line(board, PadBoard.CenterOf(5), PadBoard.CenterOf(6), Scalar.All(200), 5);
        using ImageSession session = OpenWithReference(board);

        Defect defect = Assert.Single(session.Inspect(Threshold, BlurSize, SizeTolerance).Defects);

        Assert.Equal(DefectKind.Bridge, defect.Kind);
        Assert.True(Contains(defect.Area, PadBoard.CenterOf(5)) && Contains(defect.Area, PadBoard.CenterOf(6)));
    }

    // 여러 종류의 불량이 함께 있어도 모두 알린다.
    [Fact]
    public void Inspect_DifferentDefects_ReportsEachKind()
    {
        Mat board = PadBoard.Create(missing: [0, 11]);
        Cv2.Circle(board, PadBoard.CenterOf(11), 14, Scalar.All(200), -1);
        Cv2.Line(board, PadBoard.CenterOf(5), PadBoard.CenterOf(6), Scalar.All(200), 5);
        using ImageSession session = OpenWithReference(board);

        InspectionResult result = session.Inspect(Threshold, BlurSize, SizeTolerance);

        Assert.Equal([DefectKind.Missing, DefectKind.Bridge, DefectKind.WrongSize], result.Defects.Select(defect => defect.Kind));
    }

    // 밝기가 조금 달라져도 정상으로 본다.
    [Theory]
    [InlineData(-30)]
    [InlineData(30)]
    public void Inspect_BrightnessChanged_IsOk(int brightness)
    {
        Mat board = PadBoard.Create();
        board.ConvertTo(board, -1, 1, brightness);
        using ImageSession session = OpenWithReference(board);

        Assert.True(session.Inspect(Threshold, BlurSize, SizeTolerance).IsOk);
    }

    // 이미지 크기가 기준과 다르면 검사하지 않는다.
    [Fact]
    public void Inspect_DifferentSize_ThrowsInvalidOperationException()
    {
        using ImageSession session = OpenWithReference(new Mat(50, 50, MatType.CV_8UC3, Scalar.All(200)));

        Assert.Throws<InvalidOperationException>(() => session.Inspect(Threshold, BlurSize, SizeTolerance));
    }

    // 기준을 등록하지 않으면 검사할 수 없다.
    [Fact]
    public void Inspect_NoReference_ThrowsInvalidOperationException()
    {
        using ImageSession session = new(new QueueLoader(PadBoard.Create()));
        session.Open("a.png");

        Assert.Throws<InvalidOperationException>(() => session.Inspect(Threshold, BlurSize, SizeTolerance));
    }

    // 패드가 없는 이미지는 기준으로 받지 않고 이전 기준을 유지한다.
    [Fact]
    public void RegisterReference_NoPads_KeepsPreviousReference()
    {
        using ImageSession session = OpenWithReference(new Mat(160, 200, MatType.CV_8UC3, Scalar.All(40)));

        Assert.Throws<InvalidOperationException>(() => session.RegisterReference(Threshold, BlurSize));

        Assert.Equal(PadBoard.PadCount, session.Inspect(Threshold, BlurSize, SizeTolerance).Defects.Count);
    }

    /// <summary>정상 이미지를 기준으로 등록한 뒤 검사할 이미지를 연 세션.</summary>
    private static ImageSession OpenWithReference(Mat target)
    {
        ImageSession session = new(new QueueLoader(PadBoard.Create(), target));
        session.Open("normal.png");
        session.RegisterReference(Threshold, BlurSize);
        session.Open("target.png");
        return session;
    }

    private static PadReference CreateReference()
    {
        using Mat binary = Binarize(PadBoard.Create());
        using BlobMap blobs = BlobMap.Find(binary);
        return PadReference.From(blobs);
    }

    private static Mat Binarize(Mat image)
    {
        using (image)
        {
            using Mat gray = Binarizer.ToGray(image);
            return Binarizer.Binarize(gray, Threshold, BlurSize);
        }
    }

    private static bool Contains(PixelRect area, Point point) =>
        point.X >= area.X && point.X < area.X + area.Width && point.Y >= area.Y && point.Y < area.Y + area.Height;

    private sealed class QueueLoader(params Mat[] images) : IImageLoader
    {
        private readonly Queue<Mat> _images = new(images);

        public Mat Load(string path) => _images.Dequeue();
    }
}
