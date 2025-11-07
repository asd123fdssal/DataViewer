# Excel 라이브러리 설치 문제 해결 가이드

## ClosedXML 설치 안 될 때

### 문제 원인
- .NET 버전 호환성 문제
- NuGet 소스 접근 불가
- 방화벽/프록시 문제
- 프로젝트가 .NET Framework인 경우

---

## 해결 방법 1: EPPlus 사용 (가장 권장!) ⭐

EPPlus가 ClosedXML보다 안정적이고 설치가 잘 됩니다.

### 설치 방법

#### A. Visual Studio에서:
1. **솔루션 탐색기**에서 프로젝트 우클릭
2. **NuGet 패키지 관리** 클릭
3. **찾아보기** 탭 선택
4. **"EPPlus"** 검색
5. **EPPlus** 선택 (Henkel 제작)
6. **버전 6.2.0 이상** 선택
7. **설치** 클릭

#### B. 패키지 관리자 콘솔에서:
```
Install-Package EPPlus
```

#### C. .csproj 파일에 직접 추가:
```xml
<ItemGroup>
  <PackageReference Include="EPPlus" Version="7.0.0" />
</ItemGroup>
```

### 코드 적용
1. `ExcelExporter.cs` 파일 삭제
2. `ExcelExporter_EPPlus.cs` → `ExcelExporter.cs` 이름 변경
3. 파일 상단에 추가:
   ```csharp
   using OfficeOpenXml;
   using OfficeOpenXml.Style;
   ```
4. `ExportToExcelWithEPPlus` 메서드의 주석 해제
5. 마지막 `throw new NotImplementedException()` 줄 삭제

---

## 해결 방법 2: NPOI 사용 (무료, 라이선스 문제 없음)

### 설치:
```
Install-Package NPOI
```

### 장점:
- 완전 무료
- 라이선스 제약 없음
- .xls와 .xlsx 모두 지원

---

## 해결 방법 3: CSV만 사용

Excel 라이브러리 없이도 CSV 파일은 완벽하게 동작합니다!

### CSV의 장점:
- ✅ 라이브러리 필요 없음
- ✅ Excel에서 바로 열림
- ✅ 가볍고 빠름
- ✅ 호환성 100%

### 사용 방법:
현재 코드 그대로 사용하면 자동으로 CSV로 저장됩니다.

---

## 해결 방법 4: NuGet 문제 해결

### NuGet 소스 확인:
1. Visual Studio → **도구** → **옵션**
2. **NuGet 패키지 관리자** → **패키지 소스**
3. `https://api.nuget.org/v3/index.json` 있는지 확인
4. 없으면 추가

### NuGet 캐시 삭제:
```bash
dotnet nuget locals all --clear
```

### 오프라인 설치:
1. https://www.nuget.org/packages/EPPlus 방문
2. **Download package** 클릭
3. `.nupkg` 파일 다운로드
4. Visual Studio에서 로컬 패키지로 설치

---

## 프로젝트 타입별 권장사항

### .NET 6/7/8 (최신)
```
✅ EPPlus (가장 권장)
✅ ClosedXML
✅ NPOI
```

### .NET Framework 4.8
```
✅ EPPlus (버전 4.5.3.3)
✅ NPOI
⚠️ ClosedXML (버전 확인 필요)
```

---

## EPPlus vs ClosedXML vs NPOI 비교

| 기능 | EPPlus | ClosedXML | NPOI |
|------|--------|-----------|------|
| 설치 용이성 | ⭐⭐⭐⭐⭐ | ⭐⭐⭐ | ⭐⭐⭐⭐ |
| 성능 | 빠름 | 보통 | 빠름 |
| 라이선스 | 상업용 유료* | MIT (무료) | Apache (무료) |
| 문서화 | 우수 | 우수 | 보통 |
| .xlsx 지원 | ✅ | ✅ | ✅ |
| .xls 지원 | ❌ | ❌ | ✅ |

*EPPlus는 비상업용은 무료

---

## 권장하는 최종 솔루션

### 🥇 1순위: EPPlus 사용
- 가장 안정적
- 설치 잘 됨
- 성능 우수

### 🥈 2순위: CSV 그대로 사용
- 라이브러리 필요 없음
- 완벽하게 동작
- Excel에서 열림

### 🥉 3순위: NPOI
- 완전 무료
- 라이선스 걱정 없음

---

## 추가 도움이 필요하면

### 에러 메시지 확인:
1. **출력** 창 확인 (보기 → 출력)
2. **패키지 관리자 콘솔** 메시지 확인
3. 에러 메시지 복사해서 알려주세요

### 프로젝트 정보 확인:
- .NET 버전 확인: .csproj 파일의 `<TargetFramework>` 확인
- Visual Studio 버전
- 네트워크 환경 (회사/학교인지)
