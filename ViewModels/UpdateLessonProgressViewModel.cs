namespace EduHub.ViewModels
{
    public class UpdateLessonProgressViewModel
    {
        public int LessonId { get; set; }

        public int EnrollmentId { get; set; }

        public double WatchedSeconds { get; set; }

        public double ProgressPercentage { get; set; }


        public int CourseId { get; set; }

    }
}