namespace EduHub.ViewComponents
{
    public class FooterCategoriesViewComponent : ViewComponent
    {
        private readonly CoursesBL _coursesBL;

        public FooterCategoriesViewComponent(CoursesBL coursesBL)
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