
using System.ComponentModel.DataAnnotations;

namespace EduHub.Models
{
    public class Notes
    {
        public int Id { get; set; }

        [Required]
        public int LessonId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [MaxLength(2000)]
        public string NoteContent { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public Lesson Lesson { get; set; } = null!;

        public StudentProfile Student { get; set; } = null!;
    }
}
