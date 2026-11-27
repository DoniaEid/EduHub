namespace EduHub.Models
{

    public class FavouriteCourse
    {
        public int Id { get; set; }
        public DateTime AddedAt { get; set; }

        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public Course Course { get; set; }

        public StudentProfile Student { get; set; }

    }
}
