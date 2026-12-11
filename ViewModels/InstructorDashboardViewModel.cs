namespace EduHub.ViewModels
{
    public class InstructorDashboardViewModel
    {
        public int TotalStudents { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ActiveCourses { get; set; }
        public List<Course> MyCourses { get; set; } = new List<Course>();
    }
}