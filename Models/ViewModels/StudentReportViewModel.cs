namespace StudentPerformanceManagement.Models.ViewModels
{
    public class StudentReportViewModel
    {
        public int StudentID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<CourseResultViewModel> CourseResults { get; set; }
        public int TotalMarks { get; set; }
        public double AverageMarks { get; set; }
    }

    public class CourseResultViewModel
    {


        public int ResultID { get; set; }
        public string CourseName { get; set; }
        public int Marks { get; set; }
    }
}