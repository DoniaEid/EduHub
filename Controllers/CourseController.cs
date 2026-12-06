namespace EduHub.Controllers
{
    public class CourseController : Controller
    {
        private readonly EduHubDbContext _context;

        public CourseController(EduHubDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddReview(int CourseId, int Rating, string Comment)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var studentProfile = await _context.Set<EduHub.Models.IdenityUser.StudentProfile>()
                                              .FirstOrDefaultAsync(s => s.UserId == userId);
            if (studentProfile == null)
            {
                return BadRequest("Only students can leave a review.");
            }

            var hasEnrolled = await _context.Set<EduHub.Models.CourseEnrollment>()
                                            .AnyAsync(e => e.CourseId == CourseId && e.StudentId == studentProfile.Id);

            if (!hasEnrolled)
            {
                return BadRequest("You must enroll in this course before leaving a review.");
            }

            var review = new EduHub.Models.ReviewCourse
            {
                CourseId = CourseId,
                StudentId = studentProfile.Id,
                Rating = Rating,
                Comment = Comment,
                CreatedAt = DateTime.Now
            };

            _context.Set<EduHub.Models.ReviewCourse>().Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = CourseId });
        }

        public async Task<IActionResult> Details(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Instructor).ThenInclude(i => i.User)
                .Include(c => c.Sections).ThenInclude(s => s.Lessons)
                .Include(c => c.LearningOutcome)
                .Include(c => c.CourseReviews).ThenInclude(r => r.Student).ThenInclude(s => s.User) 
                .FirstOrDefaultAsync(m => m.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            bool isEnrolled = false;
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var student = await _context.Set<EduHub.Models.IdenityUser.StudentProfile>()
                                            .FirstOrDefaultAsync(s => s.UserId == userId);
                if (student != null)
                {
                    isEnrolled = await _context.Set<EduHub.Models.CourseEnrollment>()
                                               .AnyAsync(e => e.CourseId == id && e.StudentId == student.Id);
                }
            }

            ViewBag.IsEnrolled = isEnrolled;
            

            return View(course);
        }
    }
}