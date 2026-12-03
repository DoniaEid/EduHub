

namespace EduHub.Controllers.Main
{
    public class CoursesController : Controller
    {

        CoursesBL _coursesBL;
        public CoursesController(CoursesBL coursesBL)
        {
            _coursesBL = coursesBL;
        }

        public IActionResult Course(string? TitleCourse, string ?Category,bool? IsFree)
        {
            List<Category> categories = _coursesBL.AllCategories().Keys.ToList();
            List<string> levels = _coursesBL.AllLevels();

            CourseViewModel courseViewModel = new CourseViewModel();
            courseViewModel.Categories = categories;
            courseViewModel.Levels = levels;

            ViewBag.TitleCourse = TitleCourse;
            ViewBag.Category = Category;
            ViewBag.IsFree = IsFree;
            return View(courseViewModel);
        }


        [HttpGet]
        public IActionResult FilterCourses(CourseFilterViewModel Filters)
        {
            var courses = _coursesBL.FilterCourses(Filters);

            return Json(courses);
        }

        [HttpPost]
        public IActionResult SortCourses([FromBody] SortCoursesViewModel model)
        {
            var sortedCourses = _coursesBL.SortCourses(
                model.DisplayedCourses,
                model.SortType
            );

            return PartialView("Cards_PartialView", sortedCourses);
        }
    }
}
