namespace EduHub.Models.IdenityUser
{
    public class InstructorProfile
    {

        public int Id { get; set; }

        public string Bio { get; set; }

        public string Expertise { get; set; }

        public int YearsOfExperience { get; set; }

        public string? LinkedIn { get; set; }

        public string UserId { get; set; }

        public ApplicationUser User { get; set; } //one to one

        public List<Course> Courses { get; set; } //one to many


        public List<CourseAnnouncement> CourseAnnouncements { get; set; } 



    }
}
