using System.Windows;

namespace _20241203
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
        public MainWindow()
        {
            InitializeComponent();
            InitailizeData();
        }

        private void InitailizeData()
        {
            // 新增學生資料，連結至cmbStudent
            students.Add(new Student { StudentId = "S001", StudentName = "陳小明" });
            students.Add(new Student { StudentId = "S002", StudentName = "林小華" });
            students.Add(new Student { StudentId = "S003", StudentName = "張小英" });
            cmbStudent.ItemsSource = students;
            cmbStudent.SelectedIndex = 0;
            // 新增教師資料及所授課程
            Teacher teacher1 = new Teacher("莊老師");
            teacher1.TeachingCourses.Add(new Course { CourseName = "微積分", 
                OpeningClass = "四技資工二甲", Point = 3, Tutor = teacher1, Type = "必修"});
            teacher1.TeachingCourses.Add(new Course { CourseName = "物理", 
                OpeningClass = "四技資工二甲", Point = 3, Tutor = teacher1, Type = "必修"});
            teacher1.TeachingCourses.Add(new Course { CourseName = "Linux系統概論", 
                OpeningClass = "四技資工二乙", Point = 3, Tutor = teacher1, Type = "選修"});
            Teacher teacher2 = new Teacher("林老師");
            teacher2.TeachingCourses.Add(new Course { CourseName = "資料結構", 
                OpeningClass = "四技資工二甲", Point = 3, Tutor = teacher1, Type = "必修"});
        }
    }
}