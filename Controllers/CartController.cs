using EduHub.ApplicationDBContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using EduHub.Models.IdenityUser;
using System.Security.Claims;
namespace EduHub.Controllers
{
    public class CartController : Controller
    {
        private readonly EduHubDbContext _context;

        public CartController(EduHubDbContext context)
        {
            _context = context;
        }

        public IActionResult Add(int id)
        {
            var cart = GetSessionCart();
            if (!cart.Contains(id))
            {
                cart.Add(id);
                SetSessionCart(cart);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            var cart = GetSessionCart();
            if (cart.Contains(id))
            {
                cart.Remove(id);
                SetSessionCart(cart);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Index()
        {
            var cartIds = GetSessionCart();

            if (!cartIds.Any())
            {
                return View(new List<EduHub.Models.Course>());
            }

            var coursesInCart = await _context.Courses
                .Where(c => cartIds.Contains(c.Id))
                .ToListAsync();

            return View(coursesInCart);
        }

        private List<int> GetSessionCart()
        {
            var sessionData = HttpContext.Session.GetString("UserCart");
            return sessionData == null ? new List<int>() : JsonSerializer.Deserialize<List<int>>(sessionData);
        }

        private void SetSessionCart(List<int> cart)
        {
            HttpContext.Session.SetString("UserCart", JsonSerializer.Serialize(cart));
        }

        public async Task<IActionResult> Checkout()
        {
            if (!User.Identity.IsAuthenticated)
            {
                TempData["Error"] = "You must log in to checkout.";
                return RedirectToAction("Login", "Account");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _context.Set<StudentProfile>().FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null)
            {
                return BadRequest("Student profile not found.");
            }

            var cartIds = GetSessionCart();

            if (cartIds.Any())
            {
                foreach (var courseId in cartIds)
                {
                    var alreadyEnrolled = await _context.Set<CourseEnrollment>()
                        .AnyAsync(e => e.CourseId == courseId && e.StudentId == student.Id);

                    if (!alreadyEnrolled)
                    {
                        var enrollment = new CourseEnrollment
                        {
                            CourseId = courseId,
                            StudentId = student.Id,
                            EnrollmentDate = DateTime.Now,
                            ProgressPercentage = 0
                        };
                        _context.Set<CourseEnrollment>().Add(enrollment);
                    }
                }

                await _context.SaveChangesAsync();

                HttpContext.Session.Remove("UserCart");
            }

            return View("CheckoutSuccess");
        }
    }

}