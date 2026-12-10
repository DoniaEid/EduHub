using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduHub.Controllers
{
    [Authorize(Roles = "Instructor")]
    public class InstructorController : Controller
    {
        

        private readonly InstructorBL _instructorBL;
        private readonly IWebHostEnvironment _env; 

        public InstructorController(InstructorBL instructorBL, IWebHostEnvironment env) 
        {
            _instructorBL = instructorBL;
            _env = env;
        }
        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var model = await _instructorBL.GetDashboardStatsAsync(userId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CreateCourse()
        {
            var categories = await _instructorBL.GetCategoriesAsync();

            var model = new CreateCourseViewModel
            {
                Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourse(CreateCourseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _instructorBL.GetCategoriesAsync();
                model.Categories = categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToList();
                return View(model);

            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var courseId = await _instructorBL.CreateCourseAsync(model, userId);

            if (courseId > 0)
            {
                TempData["Success"] = "Course created successfully as a Draft!";
                return RedirectToAction("Dashboard"); 
            }

            ModelState.AddModelError("", "Something went wrong while creating the course.");
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> PublishCourse(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _instructorBL.PublishCourseAsync(courseId, userId);
            return RedirectToAction("ManageCurriculum", new { id = courseId });
        }
        public IActionResult CourseBuilder()
        {
            return View();
        }

        public async Task<IActionResult> ManageCurriculum(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var course = await _instructorBL.GetCourseForBuilderAsync(id, userId);

            if (course == null) return NotFound("Course not found or you don't have permission.");

            return View(course);
        }

        [HttpPost]
        public async Task<IActionResult> AddSection(AddSectionViewModel model)
        {
            if (ModelState.IsValid)
            {
                await _instructorBL.AddSectionAsync(model);
            }
            return RedirectToAction("ManageCurriculum", new { id = model.CourseId });
        }

        [HttpPost]
        public async Task<IActionResult> AddLesson(AddLessonViewModel model)
        {
            if (ModelState.IsValid && model.VideoFile != null)
            {
               
                string videosFolder = Path.Combine(_env.WebRootPath, "Videos");
                if (!Directory.Exists(videosFolder)) Directory.CreateDirectory(videosFolder);

                string uniqueVideoName = Guid.NewGuid().ToString() + "_" + model.VideoFile.FileName;
                string videoPath = Path.Combine(videosFolder, uniqueVideoName);

                using (var fileStream = new FileStream(videoPath, FileMode.Create))
                {
                    await model.VideoFile.CopyToAsync(fileStream);
                }

                double durationInSeconds = 0;
                try
                {
                    using (var tfile = TagLib.File.Create(videoPath))
                    {
                        durationInSeconds = tfile.Properties.Duration.TotalSeconds;
                    }
                }
                catch { }

                string? uniquePdfName = null;
                if (model.AttachmentFile != null && model.AttachmentFile.Length > 0)
                {
                    string resourcesFolder = Path.Combine(_env.WebRootPath, "Resources");
                    if (!Directory.Exists(resourcesFolder)) Directory.CreateDirectory(resourcesFolder);

                    uniquePdfName = Guid.NewGuid().ToString() + "_" + model.AttachmentFile.FileName;
                    string pdfPath = Path.Combine(resourcesFolder, uniquePdfName);

                    using (var fileStream = new FileStream(pdfPath, FileMode.Create))
                    {
                        await model.AttachmentFile.CopyToAsync(fileStream);
                    }
                }
                await _instructorBL.AddLessonAsync(model, uniqueVideoName, durationInSeconds, uniquePdfName);
            }
            return RedirectToAction("ManageCurriculum", new { id = model.CourseId });
        }
        
        public async Task<IActionResult> ManageQuiz(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var quiz = await _instructorBL.GetOrCreateQuizAsync(courseId, userId);

            if (quiz == null) return NotFound("Course not found or unauthorized.");

            ViewBag.CourseId = courseId;
            return View(quiz);
        }

        
        [HttpPost]
        public async Task<IActionResult> AddQuestion(AddQuestionViewModel model)
        {
            if (ModelState.IsValid)
            {
                await _instructorBL.AddQuestionAsync(model);
                TempData["Success"] = "Question added successfully!";
            }
            else
            {
                TempData["Error"] = "Please fill all fields correctly.";
            }

            return RedirectToAction("ManageQuiz", new { courseId = model.CourseId });
        }
        [HttpPost]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _instructorBL.DeleteCourseAsync(id, userId);

            if (result)
            {
                TempData["Success"] = "Course deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Could not delete the course.";
            }

            return RedirectToAction("Dashboard");
        }
    }

}