namespace EduHub.Models
{
    public class Course
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Language { get; set; }

        public string Level { get; set; }

        public string ImageUrl { get; set; }

        public decimal BasePrice { get; set; }

        public decimal? DiscountPercentage { get; set; }

        public decimal? DiscountPrice { get; set; }

        public decimal NumberOfHours { get; set; }

        public string Status { get; set; } = "Draft";
        public bool IsFree{ get; set; }

        public int CategoryId { get; set; }

        public int InstructorId { get; set; }

        
        public Category Category { get; set; }
        public List<LearningOutcome> LearningOutcome { get; set; }

        public List<CourseEnrollment> CourseEnrollments { get; set; }

        public InstructorProfile Instructor { get; set; }

        public List<Section> Sections { get; set; }

        public List<FavouriteCourse> FavouriteCourses { get; set; }

        public List<ReviewCourse> CourseReviews { get; set; }
        public ICollection<Certificate> Certificates { get; set; }



    }

}
