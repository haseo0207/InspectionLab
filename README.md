# InspectionLab

기판 사진에서 불량 패드를 찾는 Windows 프로그램입니다. 정상 사진을 기준으로 등록하면, 다른 사진에서 **빠지거나, 붙거나, 크기가 달라진 패드**를 찾아 위치와 함께 OK/NG로 알려 줍니다.

패드는 기판에서 부품이 붙는 작은 금속 자리입니다. 아래 사진의 밝은 원이 패드입니다.

![불량 네 개를 찾은 화면](docs/images/defects.png)

파란 상자는 등록한 기준, 빨간 상자는 찾은 불량입니다.

**사용 기술:** C#, .NET 10, WPF(MVVM), OpenCV(OpenCvSharp4), CommunityToolkit.Mvvm, Microsoft.Extensions.DependencyInjection, xUnit

## 주요 기능

- 정상 사진을 기준으로 등록
- 누락, 붙음, 크기 이상 검사와 OK/NG 판정
- 불량 위치를 사진 위에 표시
- 밝기 기준, 블러 크기, 크기 허용치를 슬라이더로 조절하고 결과를 바로 확인

## 설계

```mermaid
flowchart LR
    subgraph App["InspectionLab.App (WPF)"]
        V[MainWindow] --> VM[MainWindowViewModel]
        VM --> IS[ImageService]
        VM --> FD[FileDialogService]
    end
    subgraph Core["InspectionLab.Core (OpenCV)"]
        S[ImageSession] --> L[ImageLoader]
        S --> B[Binarizer]
        S --> M[BlobMap]
        S --> I{{IInspector}}
        I -.- P1[누락]
        I -.- P2[붙음]
        I -.- P3[크기 이상]
    end
    IS -- "경로, 기준값" --> S
    S -- "PixelBuffer, 불량 좌표" --> IS
```

| 프로젝트 | 역할 |
|---|---|
| `InspectionLab.App` | 화면 표시와 사용자 입력 |
| `InspectionLab.Core` | 이미지 처리와 불량 판정 |
| `InspectionLab.Tests` | Core 테스트 |

### 화면과 검사를 분리

App 코드는 OpenCV를, Core 코드는 WPF를 쓰지 않습니다. 둘 사이에는 픽셀 배열(`PixelBuffer`)과 좌표만 오갑니다. 그래서 화면 없이 검사 로직을 테스트할 수 있고, 한쪽 기술을 바꿔도 다른 쪽에 영향이 적습니다.

### 검사 추가가 쉬운 구조

검사마다 클래스가 하나이고, 모두 `IInspector`를 구현합니다.

```csharp
public interface IInspector
{
    IReadOnlyList<Defect> Inspect(BlobMap blobs, PadReference reference);
}
```

새 검사는 클래스를 만들어 검사 목록에 더하면 되고, 기존 검사는 고치지 않습니다. 이진화와 덩어리 찾기는 한 번만 하고, 그 결과를 모든 검사가 함께 씁니다.

### 원본은 한곳에서 관리

`ImageSession`이 원본 이미지를 보관하고 해제합니다. 슬라이더를 움직이면 직전 결과가 아니라 항상 원본에서 다시 계산하므로, 여러 번 조절해도 결과가 누적되지 않습니다.

### 멈추지 않는 화면

이미지 읽기와 검사는 백그라운드에서 합니다. 슬라이더를 빠르게 움직이면 중간 값은 건너뛰고 마지막 값을 계산합니다.

### 의존성 주입

이미지 처리와 파일 선택 창을 인터페이스로 나누고 DI 컨테이너로 연결합니다. ViewModel은 WPF 대화상자나 이미지 처리 방법을 직접 알지 않습니다.

## 검사 흐름

사진 → 회색 변환 → 블러 → 이진화 → 덩어리 찾기 → 기준과 비교 → OK/NG

| 불량 | 판정 |
|---|---|
| 누락 | 패드 자리에 덩어리가 없다 |
| 붙음 | 덩어리 하나가 패드 자리를 두 곳 이상 덮는다 |
| 크기 이상 | 넓이, 폭, 높이 중 하나라도 허용치보다 많이 다르다 |

## 실행 방법

Windows와 .NET 10 SDK가 필요합니다.

```powershell
git clone https://github.com/haseo0207/InspectionLab.git
cd InspectionLab
dotnet run --project src/InspectionLab.App
```

1. `samples/normal.png`를 열고 **기준으로 등록**을 누릅니다.
2. `samples/defects.png`를 열면 불량 네 개가 표시됩니다.

테스트는 `dotnet test`로 실행합니다.

## 한계와 다음에 할 일

시험 사진은 모두 합성 이미지이며, 기판이 늘 같은 위치와 각도로 찍힌다고 가정합니다.

- 기준 마크로 기판의 위치와 각도를 먼저 맞추기
- 조금 밀린 패드를 찾는 위치 검사 추가
- 폴더 안의 사진을 한꺼번에 검사

## AI 활용

설계와 검토는 직접 했고, 코드 작성에는 AI 도구(Claude)를 사용했습니다.
