namespace EduHub.Models
{
    public class Lesson
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string? Description { get; set; }

        public string VideoUrl { get; set; }

        public double DurationInSeconds { get; set; }

        public int Order { get; set; }

        public string? ResourceUrl { get; set; }
        public bool IsPreview { get; set; } // Indicates whether the lesson is available for preview or not

        public int SectionId { get; set; }

        public Section Section { get; set; }

        public ICollection<LessonProgress> LessonProgresses { get; set; }
            = new List<LessonProgress>();



        public ICollection<Notes> Notes { get; set; } = new List<Notes>();
        public ICollection<CourseAnnouncement> CourseAnnouncements { get; set; } = new List<CourseAnnouncement>();

    }
}