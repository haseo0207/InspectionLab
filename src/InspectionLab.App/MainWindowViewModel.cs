using System.IO;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InspectionLab.App.Services;
using InspectionLab.Core.Inspection;

namespace InspectionLab.App;

public sealed partial class MainWindowViewModel(IFileDialogService dialogs, IImageService images) : ObservableObject
{
    private readonly IFileDialogService _dialogs = dialogs;
    private readonly IImageService _images = images;

    private bool _isRefreshing;
    private bool _refreshRequested;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RegisterReferenceCommand))]
    [NotifyPropertyChangedFor(nameof(MarkThickness))]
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

    [ObservableProperty]
    private int _sizeTolerancePercent = 20;

    [ObservableProperty]
    private PadReference? _reference;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(VisiblePads))]
    private InspectionResult? _result;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(VisiblePads))]
    private bool _showReference = true;

    // 블러 크기는 홀수여야 해서, 가운데 픽셀에서 양쪽으로 몇 칸인지를 조절한다.
    public int BlurSize => (BlurRadius * 2) + 1;

    // 검사하지 않은 이미지에는 기준 위치도 맞지 않으므로 표시하지 않는다.
    public IReadOnlyList<PadSpec>? VisiblePads => ShowReference && Result is not null ? Reference?.Pads : null;

    // 상자는 이미지와 함께 줄어들므로, 큰 이미지에서도 보이게 폭에 맞춰 두껍게 한다.
    public double MarkThickness => Math.Max(2, (Original?.PixelWidth ?? 0) / 300.0);

    private bool HasImage => Original is not null;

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

    [RelayCommand(CanExecute = nameof(HasImage))]
    private async Task RegisterReferenceAsync()
    {
        try
        {
            Reference = await _images.RegisterReferenceAsync((byte)Threshold, BlurSize);
            StatusText = $"기준을 등록했습니다. 패드 {Reference.Pads.Count}개";
        }
        catch (InvalidOperationException ex)
        {
            StatusText = $"기준을 등록하지 못했습니다. {ex.Message}";
        }
    }

    async partial void OnOriginalChanged(BitmapSource? value)
    {
        // 새 이미지에 이전 이미지의 판정이 남아 보이지 않게 먼저 지운다.
        Result = null;
        await RefreshAsync();
    }

    async partial void OnIsBinaryChanged(bool value) => await RefreshAsync();

    async partial void OnThresholdChanged(int value) => await RefreshAsync();

    async partial void OnBlurRadiusChanged(int value) => await RefreshAsync();

    async partial void OnSizeTolerancePercentChanged(int value) => await RefreshAsync();

    async partial void OnReferenceChanged(PadReference? value) => await RefreshAsync();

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
                Result = Original is not null && Reference is not null ? await InspectAsync() : null;
            }
        }
        finally
        {
            _isRefreshing = false;
        }
    }

    private async Task<InspectionResult?> InspectAsync()
    {
        try
        {
            return await _images.InspectAsync((byte)Threshold, BlurSize, SizeTolerancePercent / 100.0);
        }
        catch (InvalidOperationException ex)
        {
            StatusText = $"검사하지 못했습니다. {ex.Message}";
            return null;
        }
    }
}
