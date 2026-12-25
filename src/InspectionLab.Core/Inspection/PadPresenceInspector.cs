namespace InspectionLab.Core.Inspection;

/// <summary>누락: 패드가 있어야 할 자리에 덩어리가 없다.</summary>
public sealed class PadPresenceInspector : IInspector
{
    public IReadOnlyList<Defect> Inspect(BlobMap blobs, PadReference reference)
    {
        List<Defect> defects = [];
        foreach (PadSpec pad in reference.Pads)
        {
            if (blobs.At(pad.Center) is null)
            {
                defects.Add(new Defect(DefectKind.Missing, pad.Area, $"누락 ({pad.Center.X}, {pad.Center.Y})"));
            }
        }

        return defects;
    }
}
