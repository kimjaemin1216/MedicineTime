# 💊 약시간 – 약 복용 알리미 (Windows Forms)

## 실행 방법

### 요구사항
- .NET 8.0 SDK 이상
- Windows 운영체제

### 빌드 & 실행
```
dotnet run
```
또는 Visual Studio에서 `.csproj` 파일 열기 후 F5

---

## 파일 구조

```
MedicineReminder_WinForms/
├── Program.cs          ← 진입점
├── MainForm.cs         ← 메인 화면 (UI + 전체 로직)
├── Medicine.cs         ← 약 데이터 클래스
├── DataStore.cs        ← JSON 저장/불러오기
└── MedicineReminder.csproj
```

---

## 주요 기능

| 기능 | 설명 |
|------|------|
| 약 등록 | 이름·종류·시간·주의사항 입력 후 추가 |
| 실시간 시계 | 상단에 HH:mm:ss 실시간 표시 |
| 자동 알림 | 복용 시간 1분 단위 체크, 팝업 + 소리 |
| 배경 깜빡임 | 알림 발생 시 빨강/노랑 교차 |
| 행 색상 강조 | 대기=흰색, 알림발생=연빨강, 완료=연초록 |
| 복용 완료 | 버튼 클릭으로 상태 변경, 재알림 없음 |
| 수정/삭제 | 목록에서 선택 후 처리 |
| 자동 저장 | 종료 시 JSON 저장, 재시작 시 복원 |
| 자정 초기화 | 매일 00:00에 복용 상태 리셋 |
| 중복 체크 | 같은 약 이름+시간 중복 등록 방지 |

---

## 저장 위치

약 데이터는 아래 경로에 자동 저장됩니다:
```
%AppData%\MedicineReminder\medicines.json
```
