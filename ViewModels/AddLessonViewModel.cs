using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace EduHub.ViewModels
{
    public class AddLessonViewModel
    {
        public int CourseId { get; set; }
        public int SectionId { get; set; }

        [Required(ErrorMessage = "Lesson title is required")]
        public string Title { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Please upload a video")]
        public IFormFile VideoFile { get; set; }

        public bool IsPreview { get; set; }
        public IFormFile? AttachmentFile { get; set; }
    }
}