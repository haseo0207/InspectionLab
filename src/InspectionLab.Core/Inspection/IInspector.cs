namespace InspectionLab.Core.Inspection;

/// <summary>검사 하나. 찾은 덩어리를 기준과 비교해 불량을 알린다.</summary>
public interface IInspector
{
    IReadOnlyList<Defect> Inspect(BlobMap blobs, PadReference reference);
}
