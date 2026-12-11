
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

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

        [AllowAnonymous]
        public async Task<IActionResult> Profile(int id)
        {
            var instructor = await _instructorBL.GetPublicProfileAsync(id);

            if (instructor == null)
            {
                return NotFound("Instructor not found.");
            }

            return View(instructor);
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var model = await _instructorBL.GetDashboardStatsAsync(userId);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var model = await _instructorBL.GetProfileForEditAsync(userId);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfile(InstructorProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.ProfileImageFile != null && model.ProfileImageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "Images");

                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" +
                                             Path.GetFileName(model.ProfileImageFile.FileName);

                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ProfileImageFile.CopyToAsync(fileStream);
                    }

                    model.ProfileImage = uniqueFileName;
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

                await _instructorBL.UpdateProfileAsync(model, userId);

                TempData["Success"] = "Profile updated successfully!";

                return RedirectToAction("Dashboard");
            }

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

                model.Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList();

                return View(model);
            }

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "Images");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" +
                                        Path.GetFileName(model.ImageFile.FileName);

                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(fileStream);
                }

                model.ImageUrl = uniqueFileName;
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PublishCourse(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _instructorBL.PublishCourseAsync(courseId, userId);

            if (!result)
            {
                TempData["Error"] =
                    "Cannot submit course. Make sure it has at least one section and one lesson.";
            }
            else
            {
                TempData["Success"] =
                    "Course submitted successfully and is waiting for admin approval.";
            }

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

            if (course == null)
                return NotFound("Course not found or you don't have permission.");

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSection(AddSectionViewModel model)
        {
            if (model == null || model.CourseId <= 0)
                return BadRequest("Invalid course information.");

            if (ModelState.IsValid)
            {
                await _instructorBL.AddSectionAsync(model);
                TempData["Success"] = "Section added successfully!";
            }
            else
            {
                TempData["Error"] = "Please enter a valid section title.";
            }

            return RedirectToAction("ManageCurriculum", new { id = model.CourseId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddLesson(AddLessonViewModel model)
        {
            if (model == null)
                return BadRequest("Lesson data was not received.");

            int courseId = model.CourseId;

            if (courseId <= 0)
                return BadRequest("Invalid Course ID.");

            if (!ModelState.IsValid || model.VideoFile == null || model.VideoFile.Length == 0)
            {
                TempData["Error"] =
                    "Please provide a valid lesson title and video file.";

                return RedirectToAction("ManageCurriculum", new { id = courseId });
            }

            string videosFolder = Path.Combine(_env.WebRootPath, "Videos");

            if (!Directory.Exists(videosFolder))
                Directory.CreateDirectory(videosFolder);

            string uniqueVideoName = Guid.NewGuid().ToString() + "_" +
                                     Path.GetFileName(model.VideoFile.FileName);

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
            catch
            {
                // Keep duration as 0 if video metadata cannot be read.
            }

            string? uniquePdfName = null;

            if (model.AttachmentFile != null && model.AttachmentFile.Length > 0)
            {
                string resourcesFolder = Path.Combine(_env.WebRootPath, "Resources");

                if (!Directory.Exists(resourcesFolder))
                    Directory.CreateDirectory(resourcesFolder);

                uniquePdfName = Guid.NewGuid().ToString() + "_" +
                                Path.GetFileName(model.AttachmentFile.FileName);

                string pdfPath = Path.Combine(resourcesFolder, uniquePdfName);

                using (var fileStream = new FileStream(pdfPath, FileMode.Create))
                {
                    await model.AttachmentFile.CopyToAsync(fileStream);
                }
            }

            await _instructorBL.AddLessonAsync(
                model,
                uniqueVideoName,
                durationInSeconds,
                uniquePdfName
            );

            TempData["Success"] = "Lesson added successfully!";

            return RedirectToAction("ManageCurriculum", new { id = courseId });
        }

        public async Task<IActionResult> ManageQuiz(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var quiz = await _instructorBL.GetOrCreateQuizAsync(courseId, userId);

            if (quiz == null)
                return NotFound("Course not found or unauthorized.");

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

            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction("Dashboard");
        }

        public IActionResult Questions()
        {
            return View();
        }
    }
}
