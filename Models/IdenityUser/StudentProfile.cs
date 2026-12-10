namespace EduHub.Models.IdenityUser
{
    public class StudentProfile
    {
        public int Id { get; set; }

        public string? University { get; set; }

        public string? EducationLevel { get; set; }

        public string UserId { get; set; }

        public ApplicationUser User { get; set; }

        public List<CourseEnrollment> CourseEnrollments { get; set; }

        public List<FavouriteCourse> FavouriteCourses { get; set; }
        public List<ReviewCourse> CourseReviews { get; set; }

        public List<Notes> Notes { get; set; } = new List<Notes>();

        public ICollection<Certificate> Certificates { get; set; }


    }
}
