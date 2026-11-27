
namespace EduHub.Models.IdenityUser
{
    public class ApplicationUser : IdentityUser
    {

        public string FullName { get; set; }

        public string? ProfileImage { get; set; }

        public InstructorProfile? InstructorProfile { get; set; }

        public StudentProfile? StudentProfile { get; set; }



    }
}
