namespace InspectionLab.Core.Inspection;

/// <summary>크기 이상: 넓이, 폭, 높이 중 하나라도 기준과 허용치보다 많이 다르다.</summary>
/// <param name="tolerance">허용하는 차이의 비율. 0.2면 기준의 ±20%까지 정상이다.</param>
public sealed class PadSizeInspector(double tolerance) : IInspector
{
    private readonly double _tolerance = tolerance;

    public IReadOnlyList<Defect> Inspect(BlobMap blobs, PadReference reference)
    {
        List<Defect> defects = [];
        foreach (IGrouping<Blob?, PadSpec> pads in reference.Pads.GroupBy(pad => blobs.At(pad.Center)))
        {
            // 빠졌거나 붙은 패드는 다른 검사기가 알리므로 여기서는 보지 않는다.
            if (pads.Key is not Blob blob || pads.Count() > 1)
            {
                continue;
            }

            PadSpec pad = pads.Single();

            // 넓이만 보면 넓이가 같은 길쭉한 모양을 놓치므로 폭과 높이도 본다.
            (string Name, double Ratio) worst = new[]
            {
                ("넓이", Difference(blob.PixelCount, pad.PixelCount)),
                ("폭", Difference(blob.Area.Width, pad.Area.Width)),
                ("높이", Difference(blob.Area.Height, pad.Area.Height)),
            }.MaxBy(item => Math.Abs(item.Item2));
            if (Math.Abs(worst.Ratio) > _tolerance)
            {
                defects.Add(new Defect(
                    DefectKind.WrongSize, blob.Area, $"크기 이상 ({pad.Center.X}, {pad.Center.Y}) {worst.Name} {worst.Ratio:+0%;-0%}"));
            }
        }

        return defects;
    }

    private static double Difference(int actual, int expected) => (actual - expected) / (double)expected;
}
