# KMI Data Viewer - 변경 내역 (Changelog)

## v2.0 - 원본 델파이 코드 동작 정확히 재현

### 수정된 주요 동작

#### 1. CSV 파일 파싱 (CsvParser.cs)
**문제**: 자동 컬럼 감지로 구조가 달랐음  
**수정**: 
- 원본처럼 **7개 컬럼 고정** (0-6: No, Step, Item, Spec, Value, Unit, Result)
- `GetCSVCellsValue` 함수 정확히 재현
- 모든 행을 데이터로 취급 (헤더 포함)

```csharp
// 원본 델파이 로직과 동일하게 7개 컬럼만 파싱
for (int col = 0; col < 7; col++)
{
    var value = GetCsvCellValue(ref line);
    values.Add(value);
}
```

#### 2. Multi View 기능 (ParseMultipleFiles)
**문제**: SKIP_ROW, DATA_ROW 개념 누락  
**수정**:
- `SKIP_ROW = 5`: 처음 5행 건너뛰기
- `DATA_ROW = 6`: 6번째 행부터 실제 데이터
- 첫 번째 파일에서 기본 컬럼(0-3) 복사
- 각 파일의 Value, Unit 값 병합
- NG 판정 시 색상 표시를 위한 플래그 저장

```csharp
const int SKIP_ROW = 5;
const int DATA_ROW = 6;

// 원본: if nIdx = 1 then GridSheet.Clear
// 첫 파일에서만 기본 구조 생성
for (int i = SKIP_ROW; i < totalRows; i++)
{
    // NO, STEP, ITEM, SPEC 복사
    mergedRow["No"] = sourceRow["No"];
    mergedRow["Step"] = sourceRow["Step"];
    // ...
}
```

#### 3. 파일 더블클릭으로 열기
**추가**: ListView 더블클릭 이벤트 구현

```csharp
private void FileListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
{
    BtnOpen_Click(sender, e);
}
```

#### 4. 통계 항목 추출
**문제**: 로직이 단순화되어 있었음  
**수정**:
- Spec에 `~`가 포함된 항목만 추출 (범위 지정이 있는 항목)
- Step 이름 추적하여 `StepName;ItemName` 형식으로 저장
- 8번 행부터 스캔 (원본: `for i:= 8 to GridSheet.RowCount-1`)

```csharp
// 원본: if Pos('~', GridSheet.Cells[3, i])> 0 then
if (!string.IsNullOrEmpty(spec) && spec.Contains("~"))
{
    items.Add($"{currentStepName};{itemName}");
}
```

#### 5. 차트 데이터 추출
**개선**: 
- Step과 Item으로 정확히 매칭
- Spec 범위 (min~max) 추출 준비
- 모든 파일의 Value 값 수집
- LiveCharts/OxyPlot 설치 안내

### 원본과의 주요 차이점 정리

| 항목 | 원본 델파이 | 이전 C# 버전 | 수정된 C# 버전 |
|------|------------|--------------|----------------|
| CSV 컬럼 수 | 7개 고정 | 가변 | **7개 고정** ✅ |
| 헤더 처리 | 데이터로 취급 | 별도 헤더 행 | **데이터로 취급** ✅ |
| SKIP_ROW | 5 | 없음 | **5** ✅ |
| DATA_ROW | 6 | 없음 | **6** ✅ |
| 더블클릭 | 파일 열기 | 없음 | **파일 열기** ✅ |
| 통계 항목 | Spec에 ~ 있는것만 | 전체 | **~ 있는것만** ✅ |
| 그리드 색상 | NG=빨강, OK=초록 | 기본 스타일 | Badge로 표현 |

### 아직 완벽하게 재현되지 않은 부분

1. **그리드 셀 색상**: WPF DataGrid는 델파이의 `GetCellColor` 이벤트가 없음
   - 대안: Status 컬럼에 색상 Badge 표시
   
2. **차트 기능**: 라이브러리 필요
   - LiveCharts 또는 OxyPlot 설치 시 완전 구현 가능
   
3. **Excel Export**: ClosedXML 필요
   - 설치 전까지 CSV로 대체

### 테스트 방법

1. CSV 파일 구조:
   ```
   No,Step,Item,Spec,Value,Unit,Result
   1,[STEP1],Test1,10~20,15.5,mm,OK
   2,[STEP1],Test2,100~200,250,V,NG
   ```

2. Multi View 테스트:
   - 2개 이상 파일 선택
   - MULTI VIEW 버튼 클릭
   - 첫 5행 건너뛰고 6행부터 데이터 표시 확인

3. 통계 테스트:
   - Multi View 후 Statistics 탭
   - Spec에 `~`가 있는 항목만 콤보박스에 표시 확인

### 업그레이드 가이드

**v1에서 v2로 업그레이드**:
1. 새 파일 다운로드
2. 기존 프로젝트 백업
3. 새 파일로 교체
4. 빌드 및 테스트

---

**버전**: 2.0  
**수정일**: 2024-11-07  
**주요 변경**: 원본 델파이 로직 정확히 재현
