namespace EduHub.ViewModels
{
    public class CourseFilterViewModel
    {
        public string? Category { get; set; }
        public string? Price { get; set; }//Paid Only Free Only
        public string? Level { get; set; }
        public double Rating { get; set; }// >=4 & >=4.5
        public string? Title { get; set; }

    }
}
