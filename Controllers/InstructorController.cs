using Microsoft.AspNetCore.Mvc;

namespace EduHub.Controllers
{
    public class InstructorController : Controller
    {
        public IActionResult CourseBuilder()
        {
            return View();
        }
    }
}
