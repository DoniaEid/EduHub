using System.Text;
using EduHub.Services;
using Microsoft.AspNetCore.Authorization;

namespace EduHub.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AdminBL _adminBL;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AdminController(
            EduHubDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _adminBL = new AdminBL(context, userManager, roleManager, configuration, environment);
        }

        private string CurrentAdminId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        private string CurrentAdminEmail => User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? "Admin";


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            await _adminBL.EnsureAdminSeededAsync();
            var model = await _adminBL.GetDashboardAsync();
            ViewBag.PendingCoursesBadge = model.PendingCoursesCount;
            ViewBag.ActiveNav = "Dashboard";
            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> Users(string? search, string? role, string? status)
        {
            var model = await _adminBL.GetUsersAsync(search, role, status);
            ViewBag.ActiveNav = "Users";
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> UserDetails(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();
            var details = await _adminBL.GetUserDetailsAsync(id);
            if (details == null) return NotFound();
            return Json(details);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(AdminCreateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["AdminError"] = string.IsNullOrWhiteSpace(errors) ? "Invalid user details." : errors;
                return RedirectToAction(nameof(Users));
            }

            var (success, message) = await _adminBL.CreateUserAsync(request, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRoles(string userId, List<string> roles)
        {
            var (success, message) = await _adminBL.UpdateUserRolesAsync(userId, roles, CurrentAdminId, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserLock(string userId)
        {
            var (success, message) = await _adminBL.ToggleUserLockAsync(userId, CurrentAdminId, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var (success, message) = await _adminBL.DeleteUserAsync(userId, CurrentAdminId, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Users));
        }


        [HttpGet]
        public async Task<IActionResult> Courses(string? search, string? status, int? categoryId)
        {
            var model = await _adminBL.GetCoursesAsync(search, status, categoryId);
            ViewBag.PendingCoursesBadge = model.PendingCount;
            ViewBag.ActiveNav = "Courses";
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CoursePreview(int id)
        {
            var preview = await _adminBL.GetCoursePreviewAsync(id);
            if (preview == null) return NotFound();
            return Json(preview);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCourseStatus(int courseId, string status, string? reviewNotes)
        {
            var (success, message) = await _adminBL.UpdateCourseStatusAsync(courseId, status, reviewNotes, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Courses));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFeaturedCourse(int courseId)
        {
            var (success, message) = await _adminBL.ToggleFeaturedCourseAsync(courseId, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Courses));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCourseTags(int courseId, List<int> tagIds)
        {
            var (success, message) = await _adminBL.UpdateCourseTagsAsync(courseId, tagIds, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Courses));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCourse(int courseId)
        {
            var (success, message) = await _adminBL.DeleteCourseAsync(courseId, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Courses));
        }


        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            var model = await _adminBL.GetCategoriesAndTagsAsync();
            ViewBag.ActiveNav = "Categories";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(string name, string? icon)
        {
            var (success, message) = await _adminBL.CreateCategoryAsync(name, icon, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCategory(int id, string name, string? icon)
        {
            var (success, message) = await _adminBL.UpdateCategoryAsync(id, name, icon, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var (success, message) = await _adminBL.DeleteCategoryAsync(id, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateTag(string name, string? color)
        {
            var (success, message) = _adminBL.CreateTag(name, color, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateTag(int id, string name, string? color)
        {
            var (success, message) = _adminBL.UpdateTag(id, name, color, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteTag(int id)
        {
            var (success, message) = _adminBL.DeleteTag(id, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Categories));
        }


        [HttpGet]
        public async Task<IActionResult> Sales(DateTime? fromDate, DateTime? toDate, string? status, string? search)
        {
            var model = await _adminBL.GetSalesReportAsync(fromDate, toDate, status, search);
            ViewBag.ActiveNav = "Sales";
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ExportSalesCsv(DateTime? fromDate, DateTime? toDate, string? status, string? search)
        {
            var report = await _adminBL.GetSalesReportAsync(fromDate, toDate, status, search);
            var csv = _adminBL.GenerateSalesCsv(report);
            var bytes = Encoding.UTF8.GetBytes(csv);
            var fileName = $"eduhub-sales-report-{DateTime.UtcNow:yyyyMMdd-HHmm}.csv";
            return File(bytes, "text/csv", fileName);
        }


        [HttpGet]
        public async Task<IActionResult> Analytics()
        {
            var model = await _adminBL.GetAnalyticsAsync();
            ViewBag.ActiveNav = "Analytics";
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetAnalyticsData()
        {
            var model = await _adminBL.GetAnalyticsAsync();
            return Json(model);
        }


        [HttpGet]
        public async Task<IActionResult> Certificates(string? search)
        {
            var model = await _adminBL.GetCertificatesAsync(search);
            ViewBag.ActiveNav = "Certificates";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCertificate(int id)
        {
            var (success, message) = await _adminBL.DeleteCertificateAsync(id, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Certificates));
        }


        [HttpGet]
        public async Task<IActionResult> Settings()
        {
            var model = await _adminBL.GetSettingsViewModelAsync();
            ViewBag.ActiveNav = "Settings";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveSettings(PlatformSettings settings)
        {
            var (success, message) = _adminBL.SaveSettings(settings, CurrentAdminEmail);
            TempData[success ? "AdminSuccess" : "AdminError"] = message;
            return RedirectToAction(nameof(Settings));
        }
    }
}
