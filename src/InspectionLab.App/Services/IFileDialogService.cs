namespace InspectionLab.App.Services;

public interface IFileDialogService
{
    /// <summary>이미지 파일을 고르게 한다. 취소하면 null.</summary>
    string? PickImage();
}
