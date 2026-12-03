
namespace EduHub.Controllers
{
    public class HomeController : Controller
    {
        CoursesBL _coursesBL;

        public HomeController(CoursesBL coursesBL)
        {
            _coursesBL = coursesBL;
        }


        public IActionResult Index()
        {
            HomeViewModel homeViewModel = new HomeViewModel();
            homeViewModel.Categories = _coursesBL.AllCategories();
            homeViewModel.FreeCourses = _coursesBL.GetFreeCourses();
            homeViewModel.BestsellingCourses = _coursesBL.GetBestsellingCourses();
            return View(homeViewModel);
        }










    }
}
