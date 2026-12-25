namespace InspectionLab.Core.Inspection;

/// <summary>붙음: 덩어리 하나가 패드 자리를 두 곳 이상 덮고 있다.</summary>
public sealed class PadBridgeInspector : IInspector
{
    public IReadOnlyList<Defect> Inspect(BlobMap blobs, PadReference reference)
    {
        List<Defect> defects = [];
        foreach (IGrouping<Blob?, PadSpec> pads in reference.Pads.GroupBy(pad => blobs.At(pad.Center)))
        {
            if (pads.Key is Blob blob && pads.Count() > 1)
            {
                defects.Add(new Defect(DefectKind.Bridge, blob.Area, $"붙음 ({blob.Center.X}, {blob.Center.Y}) 패드 {pads.Count()}개"));
            }
        }

        return defects;
    }
}
