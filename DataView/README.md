# KMI Data Viewer - WPF C# Version

Modern WPF application converted from Delphi, featuring a clean Material Design-inspired interface for viewing and analyzing CSV data files.

## 🎨 Key Improvements from Original Delphi Code

### UI/UX Enhancements
- **Modern Material Design** - Clean, flat design with card-based layout
- **Smooth Animations** - Hover effects and transitions
- **Better Visual Hierarchy** - Clear separation of sections with shadows and spacing
- **Responsive Layout** - Adapts to window resizing
- **Color-Coded Status** - Green badges for PASS, Red badges for FAIL

### Code Architecture
- **MVVM Pattern Ready** - Structured for easy MVVM implementation
- **Async/Await Support** - Ready for asynchronous file operations
- **Better Error Handling** - Comprehensive exception handling throughout
- **Separation of Concerns** - Utility classes for CSV parsing and Excel export
- **Strongly Typed** - Full type safety with C#

### Features
- **Directory Tree Navigation** - Modern tree view for folder browsing
- **Advanced File Filtering** - Quick filters for ALL/PASS/FAIL files
- **Multi-file Comparison** - Side-by-side data comparison
- **Export Capabilities** - Excel and CSV export options
- **Statistics View** - Chart visualization support (with optional libraries)

## 🚀 Getting Started

### Prerequisites
- .NET 6.0 SDK or later
- Visual Studio 2022 (recommended) or VS Code with C# extension

### Building the Project

1. **Clone or download the project files**

2. **Restore NuGet packages** (if using optional libraries)
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

## 📦 Optional Dependencies

### For Excel Export (.xlsx)
To enable real Excel (.xlsx) format export:

1. **Install ClosedXML via NuGet Package Manager:**
   - In Visual Studio: Tools → NuGet Package Manager → Manage NuGet Packages for Solution
   - Search for "ClosedXML"
   - Install ClosedXML (version 0.102.1 or later)

2. **Or via Package Manager Console:**
   ```bash
   Install-Package ClosedXML
   ```

3. **Update ExcelExporter.cs:**
   - Add at the top: `using ClosedXML.Excel;`
   - Uncomment the implementation in `ExportToExcelWithClosedXML` method
   - Remove the `throw new NotImplementedException()` line

**Without ClosedXML:** The app will automatically fall back to CSV export with a helpful message.

### For Charts and Statistics
Choose one:

**Option 1: LiveCharts (Recommended for modern look)**
```xml
<PackageReference Include="LiveCharts.Wpf" Version="0.9.7" />
```

**Option 2: OxyPlot (More features)**
```xml
<PackageReference Include="OxyPlot.Wpf" Version="2.1.2" />
```

## 📂 File Structure

```
KMIDataViewer/
├── App.xaml                    # Application definition
├── App.xaml.cs                 # Application code-behind
├── MainWindow.xaml             # Main window UI
├── MainWindow.xaml.cs          # Main window logic
├── CsvParser.cs                # CSV parsing utilities
├── ExcelExporter.cs            # Export functionality
├── KMIDataViewer.csproj        # Project file
└── README.md                   # This file
```

## 🎯 Usage

### Basic Workflow

1. **Select Drive**
   - Choose a drive from the dropdown at the top of the directory panel

2. **Navigate to Data Folder**
   - Use the tree view to navigate to your data directory
   - Files will automatically load when you select a folder

3. **Filter Files**
   - Use the filter textbox to specify file patterns (e.g., `*.csv`)
   - Or use quick filters: ALL, PASS, FAIL

4. **View Single File**
   - Select a file and click "OPEN" to view in the REPORT tab

5. **Multi-File Comparison**
   - Select multiple files (Ctrl+Click or Shift+Click)
   - Click "MULTI VIEW" to compare files side-by-side

6. **Export Data**
   - Navigate to REPORT or MULTI VIEW tab
   - Click "SAVE (.xlsx)" to export data
   - Choose Excel (.xlsx) or CSV format
   - Note: Real .xlsx export requires ClosedXML package (see below)

7. **View Statistics**
   - After multi-view, go to STATISTICS tab
   - Select an item from the dropdown
   - Click "View Chart" to visualize data

## 🔧 Customization

### Colors
Edit the color values in `MainWindow.xaml`:
- Primary Blue: `#2196F3`
- Hover Blue: `#1976D2`
- Success Green: `#4CAF50`
- Error Red: `#F44336`
- Background: `#F5F5F5`

### Fonts
Modify in `App.xaml`:
```xml
<Setter Property="FontFamily" Value="Segoe UI"/>
<Setter Property="FontSize" Value="13"/>
```

## 🐛 Known Issues & Future Enhancements

### Current Limitations
- Chart visualization requires additional NuGet packages
- Excel export defaults to CSV without ClosedXML
- Directory tree doesn't show drive icons

### Planned Features
- [ ] Drag-and-drop file support
- [ ] Recent files list
- [ ] Search within loaded data
- [ ] Custom color themes
- [ ] Print preview functionality
- [ ] Data validation rules
- [ ] Bookmark favorite directories

## 📝 Code Comparison: Delphi vs C#

### File Loading (Simplified)

**Original Delphi:**
```pascal
procedure TFrmDataView.LoadDataFile(sFilename: String);
var StrList : TStringList;
begin
    StrList := TStringList.Create;
    try
        StrList.LoadFromFile(sFileName);
        // Process data...
    finally
        StrList.Free;
    end;
end;
```

**New C#:**
```csharp
private void LoadDataFile(string fileName)
{
    var data = CsvParser.ParseCsvFile(fileName);
    ReportDataGrid.ItemsSource = data;
}
```

Benefits:
- ✅ Cleaner syntax
- ✅ Automatic resource disposal
- ✅ Better error handling
- ✅ Strongly typed data

## 🤝 Contributing

Feel free to submit issues and enhancement requests!

## 📄 License

This is a conversion of existing Delphi code. Please maintain appropriate licensing from the original project.

## 🙏 Acknowledgments

- Original Delphi implementation
- Material Design color palette
- WPF community resources

---

**Version:** 1.0.0  
**Last Updated:** 2024  
**Framework:** .NET 6.0 / WPF
