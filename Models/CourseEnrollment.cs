namespace EduHub.Models
{
    public class CourseEnrollment
    {
        public int Id { get; set; }

        public int CourseId { get; set; }
        public int StudentId { get; set; }

        public DateTime EnrollmentDate { get; set; }

        public double ProgressPercentage { get; set; } = 0;

        public DateTime? CompletionDate { get; set; } // calculate from LessonProgresses when all lessons are completed

        public Course Course { get; set; }
        public StudentProfile Student { get; set; }

        public ICollection<LessonProgress> LessonProgresses { get; set; }
            = new List<LessonProgress>(); 


    }
}
