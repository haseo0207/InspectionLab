using OpenCvSharp;

namespace InspectionLab.Core.Inspection;

/// <summary>기준 위치마다 패드가 있는지 본다.</summary>
public sealed class PadPresenceInspector
{
    /// <param name="binary">패드가 255인 이미지. 크기가 기준과 같아야 한다.</param>
    public IReadOnlyList<Defect> Inspect(Mat binary, PadReference reference)
    {
        List<Defect> defects = [];
        foreach (PadSpec pad in reference.Pads)
        {
            if (binary.At<byte>(pad.Center.Y, pad.Center.X) == 0)
            {
                defects.Add(new Defect(DefectKind.Missing, pad.Area, $"누락 ({pad.Center.X}, {pad.Center.Y})"));
            }
        }

        return defects;
    }
}
