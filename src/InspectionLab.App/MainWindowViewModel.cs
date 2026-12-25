using System.IO;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InspectionLab.App.Services;

namespace InspectionLab.App;

public sealed partial class MainWindowViewModel(IFileDialogService dialogs, IImageService images) : ObservableObject
{
    private readonly IFileDialogService _dialogs = dialogs;
    private readonly IImageService _images = images;

    [ObservableProperty]
    private BitmapSource? _displayImage;

    [ObservableProperty]
    private string _statusText = "이미지를 열어 주세요.";

    [RelayCommand]
    private async Task OpenImageAsync()
    {
        if (_dialogs.PickImage() is not string path)
        {
            return;
        }

        try
        {
            StatusText = $"{Path.GetFileName(path)} 여는 중...";
            BitmapSource image = await _images.OpenAsync(path);
            DisplayImage = image;
            StatusText = $"{Path.GetFileName(path)} ({image.PixelWidth} × {image.PixelHeight})";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DisplayImage = null;
            StatusText = $"열지 못했습니다. {ex.Message}";
        }
    }
}
