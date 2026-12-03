

namespace EduHub.ViewComponents
{
    public class CategoriesViewComponent : ViewComponent
    {
        private readonly CoursesBL _coursesBL;

        public CategoriesViewComponent(CoursesBL coursesBL)
        {
            _coursesBL = coursesBL;
        }

        public IViewComponentResult Invoke()
        {
            var categories = _coursesBL.AllCategories().Keys.ToList();

            return View(categories);
        }
    }
}
