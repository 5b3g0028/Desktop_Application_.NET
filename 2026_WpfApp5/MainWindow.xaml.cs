using Microsoft.Win32;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using System.Windows;

namespace _2026_WpfApp5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Student> students = new List<Student>();
        List<Teacher> teachers = new List<Teacher>();
        List<Course> courses = new List<Course>();
        List<Record> records = new List<Record>();

        Student selectedStudent = null;
        Teacher selectedTeacher = null;
        Course selectedCourse = null;
        Record selectedRecord = null;
        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            // 新增學生資料
            students.Add(new Student { StudentId = "S001", StudentName = "陳小明" });
            students.Add(new Student { StudentId = "S002", StudentName = "蔣小安" });
            students.Add(new Student { StudentId = "S003", StudentName = "沈小洋" });
            StudentComboBox.ItemsSource = students;
            StudentComboBox.SelectedIndex = 0;

            // 新增教師資料
            Teacher teacher1 = new Teacher("陳定宏");
            teacher1.TeachingCourses.Add(new Course { CourseName="視窗程式設計", OpeningClass="五專三甲", Point=2, Tutor=teacher1, Type="必修"});
            teacher1.TeachingCourses.Add(new Course { CourseName="資料結構", OpeningClass="資工二丙", Point=3, Tutor=teacher1, Type="必修"});
            teacher1.TeachingCourses.Add(new Course { CourseName="計算機程式", OpeningClass="資工一丙", Point=3, Tutor=teacher1, Type="必修"});

            Teacher teacher2 = new Teacher("李育強");
            teacher2.TeachingCourses.Add(new Course { CourseName="普通數學", OpeningClass="教育學程", Point=2, Tutor=teacher2, Type="必修"});
            teacher2.TeachingCourses.Add(new Course { CourseName="微積分", OpeningClass="資工二甲", Point=3, Tutor=teacher2, Type="必修"});
            teacher2.TeachingCourses.Add(new Course { CourseName="程式設計", OpeningClass="資工一甲", Point=3, Tutor=teacher2, Type="必修"});

            Teacher teacher3 = new Teacher("林怡君");
            teacher3.TeachingCourses.Add(new Course { CourseName="資料庫系統", OpeningClass="資工三甲", Point=3, Tutor=teacher3, Type="必修"});
            teacher3.TeachingCourses.Add(new Course { CourseName="作業系統", OpeningClass="資工三乙", Point=3, Tutor=teacher3, Type="必修"});
            teacher3.TeachingCourses.Add(new Course { CourseName="人工智慧", OpeningClass="資工四甲", Point=3, Tutor=teacher3, Type="選修"});

            teachers.Add(teacher1);
            teachers.Add(teacher2);
            teachers.Add(teacher3);

            // 將課程加入 TreeView
            TeacherTreeView.ItemsSource = teachers; 

            // 將所有課程加入 courses 列表
            foreach (var teacher in teachers)
            {
                foreach (var course in teacher.TeachingCourses)
                {
                    courses.Add(course);
                }
            }
            CourseListBox.ItemsSource = courses;
        }

        private void StudentComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedStudent = StudentComboBox.SelectedItem as Student;
            StatusTextBlock.Text = $"已選擇學生: {selectedStudent.StudentName}";
        }

        private void TeacherTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (TeacherTreeView.SelectedItem is Teacher)
            {
                selectedTeacher = TeacherTreeView.SelectedItem as Teacher;
                StatusTextBlock.Text = $"已選擇教師: {selectedTeacher.TeacherName}";
            }
            if (TeacherTreeView.SelectedItem is Course)
            {
                selectedCourse = TeacherTreeView.SelectedItem as Course;
                StatusTextBlock.Text = $"已選擇課程: {selectedCourse.CourseName}";
            }
        }

        private void CourseListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedCourse = CourseListBox.SelectedItem as Course;
            if (selectedCourse != null)
            {
                StatusTextBlock.Text = $"已選擇課程: {selectedCourse.CourseName}";
            }
        }

        private void AddCourseButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedStudent == null || selectedCourse == null)
            {
                MessageBox.Show("請先選擇學生和課程！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                Record newRecord = new Record
                {
                    SelectedStudent = selectedStudent,
                    SelectedCourse = selectedCourse,
                };

                foreach (Record r in records)
                {
                    if (r.Equals(newRecord))
                    {
                        MessageBox.Show("該學生已選擇此課程！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
                records.Add(newRecord);
                RecordListView.ItemsSource = records;
                RecordListView.Items.Refresh();
            }
        }

        private void DeleteCourseButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedRecord != null)
            {
                records.Remove(selectedRecord);
                RecordListView.ItemsSource = records;
                RecordListView.Items.Refresh();
            }
            else
            {
                MessageBox.Show("請先選擇要刪除的紀錄！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RecordListView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedRecord = RecordListView.SelectedItem as Record;
            if (selectedRecord != null)
            {
                StatusTextBlock.Text = $"已選擇紀錄: {selectedRecord.SelectedStudent.StudentName} - {selectedRecord.SelectedCourse.CourseName}";
            }
            else
            {
                StatusTextBlock.Text = "未選擇紀錄";
            }
        }

        private void SaveCourseButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "儲存課程紀錄",
                DefaultExt = "json",
                AddExtension = true
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
                    WriteIndented = true,
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                }; 

                string jsonString = JsonSerializer.Serialize(records, options);
                File.WriteAllText(saveFileDialog.FileName, jsonString);
            }
        }
    }
}