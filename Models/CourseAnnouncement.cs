namespace EduHub.Models
{
    public class CourseAnnouncement
    {
        public int Id { get; set; }

        [Required]
        public int LessonId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string? Description { get; set; }

        public string? FileUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public int InstructorId { get; set; }

        public Lesson Lesson { get; set; }

        public InstructorProfile Instructor { get; set; }
    }
}