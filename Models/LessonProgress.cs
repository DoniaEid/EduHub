namespace EduHub.Models
{
    public class LessonProgress
    {
        public int Id { get; set; }

        public int LessonId { get; set; }

        public int EnrollmentId { get; set; }

        public double WatchedSeconds { get; set; }

        public double ProgressPercentage { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime? LastWatchedAt { get; set; }

        public CourseEnrollment Enrollment { get; set; }
        public Lesson Lesson { get; set; }

    }
}
