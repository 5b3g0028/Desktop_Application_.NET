# 2026 WPF 選課系統

## ver1 (2026/11/25)
新增 WPF 選課系統的 UI 與資料模型

### 新增功能：
- 修改 `MainWindow.xaml`，設計選課系統的 UI，包括：
  - 視窗標題、`Grid` 行列定義、`StackPanel`、`StatusBar`。
  - 新增 `TabControl`，分為「以教師分類課程」與「所有課程」。
  - 新增按鈕（選課、退選、存檔）與 `ListView`。
- 在 `MainWindow.xaml.cs` 中：
  - 新增 `InitializeData` 方法，初始化學生、教師與課程資料。
  - 綁定資料至 UI 控件（如 `StudentComboBox`、`CourseListBox`）。
- 新增數據模型：
  - `Course.cs`：定義課程屬性。
  - `Record.cs`：定義選課記錄。
  - `Student.cs`：定義學生屬性，並覆寫 `ToString`。
  - `Teacher.cs`：定義教師屬性與授課課程集合。
- 新增圖片資源：
  - `teacher.png` 與 `course.png`。
- 更新 `2026_WpfApp5.csproj`，將 `teacher.png` 設為 `Resource` 類型。

## ver2 (2026/12/02)
改進 WPF 選課系統功能與介面

### 新增功能：
- 新增圖片資源並將其設為應用程式資源；
- 調整視窗標題與尺寸；
- 為 `StudentComboBox`、`TeacherTreeView`、`CourseListBox` 和按鈕新增事件處理器；
- 新增資料模板以改善課程與教師的顯示；
- 新增選課邏輯，包含選課檢查與紀錄顯示；
- 優化使用者介面與互動體驗。

## ver 3 (2026/12/09)
新增選課記錄存檔功能

### 新增功能：

- 新增選課紀錄存檔功能
- 相關事件處理器  
- 為按鈕新增 `Click` 事件處理器，包括 `DeleteCourseButton_Click` 和 `SaveCourseButton_Click`，分別實現刪除選課紀錄與存檔功能。  
- 新增 `RecordListView_SelectionChanged` 事件處理器，更新選取紀錄的狀態顯示。  
- 新增 JSON 檔案儲存功能，使用 `SaveFileDialog` 讓使用者選擇儲存位置，並透過 `System.Text.Json` 序列化資料。  
- 引入必要的命名空間以支援檔案操作與 JSON 處理。  
- 更新 `README.md`，記錄 `ver 3` 的新增功能與變更內容。
