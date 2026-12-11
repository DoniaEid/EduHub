using System.ComponentModel.DataAnnotations;

namespace EduHub.ViewModels
{
    public class AddSectionViewModel
    {
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Section title is required")]
        public string Title { get; set; }
    }
}