using Microsoft.Win32;

namespace InspectionLab.App.Services;

public sealed class FileDialogService : IFileDialogService
{
    public string? PickImage()
    {
        // 부모 창을 넘기지 않으면 WPF가 현재 활성 창을 부모로 쓴다.
        OpenFileDialog dialog = new() { Filter = "이미지|*.png;*.jpg;*.jpeg;*.bmp" };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
