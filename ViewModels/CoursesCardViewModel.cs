namespace EduHub.ViewModels
{
    public class CoursesCardViewModel
    {
        public int Id { get; set; }
        public string Category { get; set; }

        public string Title { get; set; }

        public string NameInstructor { get; set; }

        public double AverageRate { get; set; }

        public string ImageUrl { get; set; }
        public long NumberOfStudents { get; set; }

        public decimal NumberOfHours { get; set; }

        public string Level { get; set; }

        public decimal originalPrice { get; set; }

        public decimal? discountedPrice { get; set; }

        public bool Isfree { get; set; }
    }
}
