

namespace EduHub.Controllers
{
    public class CourseController : Controller
    {
        private readonly CourseBL _courseBL;

        public CourseController(CourseBL courseBL)
        {
            _courseBL = courseBL;
        }

        // Add Review
        [HttpPost]
        public async Task<IActionResult> AddReview(
            int CourseId,
            int Rating,
            string Comment)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _courseBL.AddReviewAsync(
                CourseId,
                userId,
                Rating,
                Comment
            );

            if (!result)
                return BadRequest("Only enrolled students can leave a review.");

            return RedirectToAction(nameof(Details), new { id = CourseId });
        }


        // Course Details
        public async Task<IActionResult> Details(int id)
        {
            var course = await _courseBL.GetCourseDetailsAsync(id);

            if (course == null)
                return NotFound();

            bool isEnrolled = false;

            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!string.IsNullOrEmpty(userId))
                {
                    isEnrolled = await _courseBL.IsStudentEnrolledAsync(
                        id,
                        userId
                    );
                }
            }

            ViewBag.IsEnrolled = isEnrolled;

            return View(course);
        }


        // Course Player
        public async Task<IActionResult> CoursePlayer(int id)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            var model = await _courseBL.ContainCourse(id, User);

            if (model == null || model.EnrollmentId == 0)
                return Forbid();
            model.CourseId = id;
            model.CourseTitle = (await _courseBL.GetCourseDetailsAsync(id))?.Title ?? "Course Content";
            return View(model);
        }


        // Update Lesson Progress
        [HttpPost]
        public async Task<IActionResult> UpdateLessonProgress(
            UpdateLessonProgressViewModel model)
        {
            if (!User.Identity.IsAuthenticated)
                return Unauthorized();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Save lesson progress
                var result = await _courseBL.UpdateLessonProgressAsync(
                    model,
                    User
                );

                // Get updated course progress
                var courseProgress = await _courseBL.GetCourseProgressAsync(
                    model.EnrollmentId
                );

                return Json(new
                {
                    success = true,
                    lessonProgressId = result,
                    courseProgress = courseProgress
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
