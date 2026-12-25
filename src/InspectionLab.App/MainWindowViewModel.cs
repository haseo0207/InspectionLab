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

    private bool _isRefreshing;
    private bool _refreshRequested;

    [ObservableProperty]
    private BitmapSource? _original;

    [ObservableProperty]
    private BitmapSource? _displayImage;

    [ObservableProperty]
    private string _statusText = "이미지를 열어 주세요.";

    [ObservableProperty]
    private bool _isBinary;

    [ObservableProperty]
    private int _threshold = 128;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BlurSize))]
    private int _blurRadius = 2;

    // 블러 크기는 홀수여야 해서, 가운데 픽셀에서 양쪽으로 몇 칸인지를 조절한다.
    public int BlurSize => (BlurRadius * 2) + 1;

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
            Original = await _images.OpenAsync(path);
            StatusText = $"{Path.GetFileName(path)} ({Original.PixelWidth} × {Original.PixelHeight})";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Original = null;
            StatusText = $"열지 못했습니다. {ex.Message}";
        }
    }

    async partial void OnOriginalChanged(BitmapSource? value) => await RefreshAsync();

    async partial void OnIsBinaryChanged(bool value) => await RefreshAsync();

    async partial void OnThresholdChanged(int value) => await RefreshAsync();

    async partial void OnBlurRadiusChanged(int value) => await RefreshAsync();

    // 계산 중에 값이 여러 번 바뀌면 중간 값은 건너뛰고, 끝난 뒤 마지막 값으로 한 번만 더 계산한다.
    private async Task RefreshAsync()
    {
        _refreshRequested = true;
        if (_isRefreshing)
        {
            return;
        }

        _isRefreshing = true;
        try
        {
            while (_refreshRequested)
            {
                _refreshRequested = false;
                DisplayImage = IsBinary && Original is not null
                    ? await _images.BinarizeAsync((byte)Threshold, BlurSize)
                    : Original;
            }
        }
        finally
        {
            _isRefreshing = false;
        }
    }
}
