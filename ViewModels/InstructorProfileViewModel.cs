using System.ComponentModel.DataAnnotations;
namespace EduHub.ViewModels
{
    public class InstructorProfileViewModel
    {
        [Required] public string FullName { get; set; }
        public string? ProfileImage { get; set; } 
        public string? Bio { get; set; }
        public string? Expertise { get; set; }
        public int YearsOfExperience { get; set; }
        public IFormFile? ProfileImageFile { get; set; }
        public string? LinkedIn { get; set; }
    }
}