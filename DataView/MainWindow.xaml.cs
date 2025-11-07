#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace KMIDataViewer
{
    public partial class MainWindow : Window
    {
        // 시작 기본 경로: 내 문서(원하면 @"D:\DataLogs" 등으로 변경)
        private string _currentDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        private const string DummyNodeMarker = "__DUMMY__";

        private sealed class FileEntry
        {
            public string FileName { get; set; } = "";
            public string FileDate { get; set; } = "";
            public string FileSize { get; set; } = "";
            public string Status { get; set; } = "";
        }

        public MainWindow()
        {
            InitializeComponent();

            // 먼저 DATA LIST 탭을 띄워서 ListView가 생성되도록
            MainTabControl.SelectedIndex = 0;

            // 화면 렌더 완료 후 초기화(Null 안전)
            this.ContentRendered += (_, __) => PostLoadInit();

            Title = $"KMI DATA Viewer - {GenUtils.GetExeVersion()}";
            StatusBarText.Text = "Ready";
        }

        private void PostLoadInit()
        {
            // 기본 디렉토리 보정
            if (string.IsNullOrWhiteSpace(_currentDirectory) || !Directory.Exists(_currentDirectory))
            {
                var drive = DriveInfo.GetDrives().FirstOrDefault(d => d.DriveType == DriveType.Fixed || d.DriveType == DriveType.Removable);
                _currentDirectory = drive?.Name ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }

            InitDrives();
            InitFilters();
            InitGrids();
            LoadDirectoryTree(_currentDirectory);

            // 컨트롤 생성 이후 호출
            Dispatcher.InvokeAsync(RefreshFileList, System.Windows.Threading.DispatcherPriority.Loaded);
        }

        #region 초기화/트리
        private void InitDrives()
        {
            DriveComboBox.Items.Clear();
            foreach (var d in DriveInfo.GetDrives().Where(dd => dd.DriveType == DriveType.Fixed || dd.DriveType == DriveType.Removable))
                DriveComboBox.Items.Add(new ComboBoxItem { Content = d.Name });
            if (DriveComboBox.Items.Count > 0) DriveComboBox.SelectedIndex = 0;
        }

        private void InitFilters() => FilterTextBox.Text = "*.csv";

        private void InitGrids()
        {
            ReportDataGrid.AutoGenerateColumns = false;
            MultiViewDataGrid.AutoGenerateColumns = false;
        }

        private void DriveComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DriveComboBox.SelectedItem is ComboBoxItem item)
            {
                var drive = item.Content?.ToString();
                if (!string.IsNullOrWhiteSpace(drive) && Directory.Exists(drive))
                {
                    _currentDirectory = drive;
                    LoadDirectoryTree(_currentDirectory);
                    RefreshFileList();
                }
            }
        }

        private void DirectoryTreeView_ItemExpanded(object sender, RoutedEventArgs e)
        {
            if (e.Source is not TreeViewItem item) return;

            // 이미 로드한 적 있으면 패스
            if (!(item.Items.Count == 1 && item.Items[0] is string s && s == DummyNodeMarker))
                return;

            item.Items.Clear();

            var parentPath = item.Tag as string;
            if (string.IsNullOrWhiteSpace(parentPath)) return;

            try
            {
                foreach (var dir in Directory.EnumerateDirectories(parentPath))
                {
                    try
                    {
                        var di = new DirectoryInfo(dir);

                        // 숨김/시스템 폴더는 스킵(원하면 제거 가능)
                        if ((di.Attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0)
                            continue;

                        // 접근 권한 없는 폴더는 스킵
                        _ = di.GetAccessControl(); // 권한 체크 시도
                        item.Items.Add(CreateDirectoryItem(di.FullName));
                    }
                    catch
                    {
                        // UnauthorizedAccess / PathTooLong 등은 무시
                    }
                }
            }
            catch
            {
                // 루트 권한 문제 등은 무시
            }
        }

        private void LoadDirectoryTree(string rootPath)
        {
            DirectoryTreeView.Items.Clear();
            if (string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath)) return;

            var rootItem = CreateDirectoryItem(rootPath, rootPath); // 루트는 FullName 표시
            DirectoryTreeView.Items.Add(rootItem);
            rootItem.IsExpanded = true; // 펼치면 Expanded에서 자식이 채워짐
        }

        private TreeViewItem MakeDirNode(DirectoryInfo dir, bool showFullName = false)
        {
            var tvi = new TreeViewItem { Header = showFullName ? dir.FullName : dir.Name, Tag = dir.FullName };
            try
            {
                foreach (var sub in dir.GetDirectories())
                    tvi.Items.Add(new TreeViewItem { Header = sub.Name, Tag = sub.FullName });
            }
            catch { /* 권한 오류 무시 */ }
            return tvi;
        }

        private void DirectoryTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (DirectoryTreeView.SelectedItem is TreeViewItem tvi)
            {
                var path = tvi.Tag?.ToString();
                if (!string.IsNullOrWhiteSpace(path) && Directory.Exists(path))
                {
                    _currentDirectory = path;
                    RefreshFileList();
                }
            }
        }
        #endregion

        #region 파일 리스트
        private T? TryFind<T>(string name) where T : class => FindName(name) as T;

        private bool TryGetFileListView(out ListView lv)
        {
            lv = FileListView ?? TryFind<ListView>("FileListView");
            return lv != null;
        }

        private void RefreshFileList()
        {
            try
            {
                if (!TryGetFileListView(out var lv))
                {
                    Dispatcher.InvokeAsync(RefreshFileList, System.Windows.Threading.DispatcherPriority.Loaded);
                    return;
                }

                var pattern = (FilterTextBox ?? TryFind<TextBox>("FilterTextBox"))?.Text?.Trim();
                if (string.IsNullOrWhiteSpace(pattern)) pattern = "*.csv";

                if (string.IsNullOrWhiteSpace(_currentDirectory) || !Directory.Exists(_currentDirectory))
                {
                    _currentDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    if (!Directory.Exists(_currentDirectory))
                        _currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                }

                var files = Directory.EnumerateFiles(_currentDirectory, pattern, SearchOption.TopDirectoryOnly)
                                     .OrderByDescending(File.GetLastWriteTime)
                                     .ToList();

                var list = files.Select(f =>
                {
                    var fi = new FileInfo(f);
                    var status = fi.Name.Contains("-O.", StringComparison.OrdinalIgnoreCase) ? "OK"
                               : fi.Name.Contains("-X.", StringComparison.OrdinalIgnoreCase) ? "NG" : "";
                    return new FileEntry
                    {
                        FileName = fi.Name,
                        FileDate = fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        FileSize = $"{fi.Length:N0} Byte",
                        Status = status
                    };
                }).ToList();

                lv.ItemsSource = list;
                (FileCountLabel ?? TryFind<TextBlock>("FileCountLabel"))!.Text =
                    $"TOTAL: {list.Count}  OK: {list.Count(x => x.Status == "OK")}, NG: {list.Count(x => x.Status == "NG")}";
                StatusBarText.Text = _currentDirectory;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"파일 목록 로드 오류: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnFilter_Click(object sender, RoutedEventArgs e) => RefreshFileList();

        private void FilterRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            var tag = (sender as RadioButton)?.Tag?.ToString();
            FilterTextBox.Text = tag switch
            {
                "ALL" => "*.csv",
                "PASS" => "*-O.csv",
                "FAIL" => "*-X.csv",
                _ => "*.csv"
            };
            RefreshFileList();
        }

        private void BtnSelectAll_Click(object sender, RoutedEventArgs e)
        {
            try { FileListView.SelectAll(); FileListView.Focus(); }
            catch
            {
                if (FileListView.ItemsSource is System.Collections.IEnumerable en)
                {
                    FileListView.SelectedItems.Clear();
                    foreach (var it in en) FileListView.SelectedItems.Add(it);
                }
            }
        }
        #endregion

        #region 열기(더블클릭/버튼)
        private static TVisual? FindAncestor<TVisual>(DependencyObject? current) where TVisual : DependencyObject
        {
            while (current != null)
            {
                if (current is TVisual t) return t;
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
        }

        private static object? GetProp(object? target, string prop)
        {
            if (target == null) return null;
            var pi = target.GetType().GetProperty(prop, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            return pi?.GetValue(target, null);
        }

        private string? GetSelectedSinglePath()
        {
            var item = FileListView.SelectedItem;
            var fileName = GetProp(item, "FileName") as string;
            if (string.IsNullOrWhiteSpace(fileName)) return null;
            var full = Path.Combine(_currentDirectory, fileName);
            return File.Exists(full) ? full : null;
        }

        private void OpenReportByPath(string fullPath)
        {
            var data = CsvParser.ParseCsvFile(fullPath);
            BuildReportColumns(data);
            ReportDataGrid.ItemsSource = data;
            MainTabControl.SelectedIndex = 1;
            StatusBarText.Text = $"OPEN: {fullPath}";
        }

        private void FileListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                var lvi = FindAncestor<ListViewItem>(e.OriginalSource as DependencyObject);
                if (lvi == null) return;

                var dataItem = FileListView.ItemContainerGenerator.ItemFromContainer(lvi);
                var fileName = GetProp(dataItem, "FileName") as string;
                if (string.IsNullOrWhiteSpace(fileName)) return;

                var fullPath = Path.Combine(_currentDirectory, fileName);
                if (!File.Exists(fullPath))
                {
                    MessageBox.Show("파일이 존재하지 않습니다:\n" + fullPath);
                    return;
                }

                OpenReportByPath(fullPath);
                e.Handled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("열기 오류: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnOpen_Click(object sender, RoutedEventArgs e)
        {
            var path = GetSelectedSinglePath();
            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("파일을 선택하세요.");
                return;
            }
            OpenReportByPath(path);
        }
        #endregion

        #region REPORT 컬럼(딕셔너리 키로 수동 생성)
        private void BuildReportColumns(List<Dictionary<string, object>> data)
        {
            ReportDataGrid.Columns.Clear();
            if (data == null || data.Count == 0) return;

            foreach (var key in data[0].Keys)
            {
                ReportDataGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = key,
                    Binding = new Binding($"[{key}]") { FallbackValue = "", TargetNullValue = "" },
                    Width = DataGridLength.Auto
                });
            }
        }
        #endregion

        #region MULTI VIEW (파일명 헤더, RESULT 제거)
        private List<string> GetSelectedFilePaths()
        {
            var list = new List<string>();
            foreach (var obj in FileListView.SelectedItems)
            {
                var fileName = GetProp(obj, "FileName") as string ?? "";
                if (fileName.Length == 0) continue;
                var full = Path.Combine(_currentDirectory, fileName);
                if (File.Exists(full)) list.Add(full);
            }
            return list;
        }

        private void BtnMultiView_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var files = GetSelectedFilePaths();
                if (files.Count == 0)
                {
                    MessageBox.Show("멀티뷰로 비교할 CSV 파일을 선택하세요.");
                    return;
                }

                if (files.Count == 1)
                {
                    OpenReportByPath(files[0]);
                    return;
                }

                var merged = CsvParser.ParseMultipleFiles(files);
                BuildMultiViewColumns(files);
                MultiViewDataGrid.ItemsSource = merged;

                MainTabControl.SelectedIndex = 2;
                StatusBarText.Text = $"MULTI VIEW: {files.Count} file(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"멀티뷰 처리 오류: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BuildMultiViewColumns(List<string> filePaths)
        {
            MultiViewDataGrid.Columns.Clear();

            MultiViewDataGrid.Columns.Add(MakeTextCol("NO", "NO", 90, TextAlignment.Center));
            MultiViewDataGrid.Columns.Add(MakeTextCol("STEP", "STEP", 180, TextAlignment.Left));
            MultiViewDataGrid.Columns.Add(MakeTextCol("ITEM", "ITEM", 240, TextAlignment.Left));
            MultiViewDataGrid.Columns.Add(MakeTextCol("SPEC", "SPEC", 160, TextAlignment.Left));

            for (int i = 0; i < filePaths.Count; i++)
            {
                var headerName = System.IO.Path.GetFileNameWithoutExtension(filePaths[i]);
                if (headerName.Length > 32) headerName = headerName.Substring(0, 32) + "…";
                MultiViewDataGrid.Columns.Add(MakeValueColumn(headerName, $"VALUE_{i + 1}", 140));
            }

            MultiViewDataGrid.Columns.Add(MakeTextCol("UNIT", "UNIT", 100, TextAlignment.Center));
        }

        private DataGridTextColumn MakeTextCol(string header, string key, double width, TextAlignment align)
        {
            var col = new DataGridTextColumn
            {
                Header = header,
                Binding = new Binding($"[{key}]") { FallbackValue = "", TargetNullValue = "" },
                Width = width
            };
            var style = new Style(typeof(TextBlock));
            style.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, align));
            style.Setters.Add(new Setter(TextBlock.PaddingProperty, new Thickness(6, 0, 6, 0)));
            col.ElementStyle = style;
            return col;
        }

        private DataGridTextColumn MakeValueColumn(string header, string valueKey, double width)
        {
            var col = MakeTextCol(header, valueKey, width, TextAlignment.Right);
            var style = new Style(typeof(TextBlock));
            style.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Right));
            style.Setters.Add(new Setter(TextBlock.PaddingProperty, new Thickness(6, 0, 6, 0)));
            col.ElementStyle = style;
            return col;
        }
        #endregion

        #region Export / 폴더 열기
        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var sfd = new Microsoft.Win32.SaveFileDialog
                {
                    Title = "Export",
                    Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV file (*.csv)|*.csv|All files (*.*)|*.*",
                    FileName = "export.xlsx"
                };

                if (sfd.ShowDialog() != true) return;

                switch (MainTabControl.SelectedIndex)
                {
                    case 1: ExcelExporter.Export(ReportDataGrid, sfd.FileName); break;
                    case 2: ExcelExporter.Export(MultiViewDataGrid, sfd.FileName); break;
                    default:
                        MessageBox.Show("Report 또는 Multi View 탭에서 내보내기 해주세요.");
                        return;
                }

                MessageBox.Show($"Saved:\n{sfd.FileName}", "Export Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export 오류: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private TreeViewItem CreateDirectoryItem(string fullPath, string? headerOverride = null)
        {
            var header = headerOverride ?? System.IO.Path.GetFileName(fullPath);
            if (string.IsNullOrEmpty(header)) header = fullPath; // 루트 같은 경우

            var tvi = new TreeViewItem
            {
                Header = header,
                Tag = fullPath
            };

            // 자식이 있는지 아직 모름 → 일단 더미 하나를 넣어둠
            tvi.Items.Add(DummyNodeMarker);
            return tvi;
        }



        private void BtnShowDirectory_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Directory.Exists(_currentDirectory))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = _currentDirectory,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"폴더 열기 오류: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion
    }
}
