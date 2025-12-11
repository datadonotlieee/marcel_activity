namespace _231915boborolMVCCRUDOPERATION.Models
{
    /// <summary>
    /// View Model for Login
    /// </summary>
    public class LoginViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }

    /// <summary>
    /// View Model for Dashboard Statistics
    /// </summary>
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalCourses { get; set; }
        public int MaleStudents { get; set; }
        public int FemaleStudents { get; set; }
        public double MalePercentage { get; set; }
        public double FemalePercentage { get; set; }
        public List<CourseStatViewModel> StudentsPerCourse { get; set; } = new();
        public List<GenderStatViewModel> GenderDistribution { get; set; } = new();
        public string UserName { get; set; } = "Admin";
    }

    /// <summary>
    /// View Model for Course Statistics
    /// </summary>
    public class CourseStatViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int Value { get; set; }
        public double Percentage { get; set; }
        public string Color { get; set; } = string.Empty;
    }

    /// <summary>
    /// View Model for Gender Statistics
    /// </summary>
    public class GenderStatViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
        public string Color { get; set; } = string.Empty;
    }

    /// <summary>
    /// View Model for Reports
    /// </summary>
    public class ReportsViewModel
    {
        public List<_231915boborolSTUDENTMODEL> Students { get; set; } = new();
        public List<_231915boborolCOURSEMODEL> Courses { get; set; } = new();
        public List<CourseReportViewModel> CourseReports { get; set; } = new();
        public List<BirthdayCelebrantViewModel> BirthdayCelebrants { get; set; } = new();
        public string ActiveReport { get; set; } = "all-students";
        public string SelectedMonth { get; set; } = "all";
    }

    /// <summary>
    /// View Model for Course Report
    /// </summary>
    public class CourseReportViewModel
    {
        public int CourseId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int StudentCount { get; set; }
        public double Percentage { get; set; }
    }

    /// <summary>
    /// View Model for Birthday Celebrants
    /// </summary>
    public class BirthdayCelebrantViewModel
    {
        public string Month { get; set; } = string.Empty;
        public int MonthNumber { get; set; }
        public int Count { get; set; }
        public List<_231915boborolSTUDENTMODEL> Students { get; set; } = new();
    }

    /// <summary>
    /// View Model for Student Form (Create/Edit)
    /// </summary>
    public class StudentFormViewModel
    {
        public _231915boborolSTUDENTMODEL Student { get; set; } = new();
        public List<_231915boborolCOURSEMODEL> Courses { get; set; } = new();
        public bool IsEdit { get; set; }
    }
}
