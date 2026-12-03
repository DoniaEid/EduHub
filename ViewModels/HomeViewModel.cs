namespace EduHub.ViewModels
{
    public class HomeViewModel
    {

        public Dictionary<Category, int> Categories { get; set; }

        public List<CoursesCardViewModel> FreeCourses { get; set; }

        public List<CoursesCardViewModel> BestsellingCourses{ get; set; }


    }
}
