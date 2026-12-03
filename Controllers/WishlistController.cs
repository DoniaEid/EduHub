using EduHub.ApplicationDBContext;
using EduHub.Models;
using EduHub.Models.IdenityUser;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Security.Claims;

namespace EduHub.Controllers
{
    public class WishlistController : Controller
    {
        private readonly EduHubDbContext _context;

        public WishlistController(EduHubDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Add(int id)
        {
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var student = await _context.Set<StudentProfile>().FirstOrDefaultAsync(s => s.UserId == userId);

                if (student != null)
                {
                    var exists = await _context.Set<FavouriteCourse>().AnyAsync(f => f.CourseId == id && f.StudentId == student.Id);
                    if (!exists)
                    {
                        _context.Set<FavouriteCourse>().Add(new FavouriteCourse
                        {
                            CourseId = id,
                            StudentId = student.Id,
                            AddedAt = DateTime.Now
                        });
                        await _context.SaveChangesAsync();
                    }
                }
            }
            else
            {
                var wishlist = GetSessionWishlist();
                if (!wishlist.Contains(id))
                {
                    wishlist.Add(id);
                    SetSessionWishlist(wishlist);
                }
            }

            return RedirectToAction("Details", "Course", new { id = id });
        }

        public async Task<IActionResult> Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                TempData["Error"] = "You must log in to view your wishlist.";
                return RedirectToAction("Login", "Account"); 
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _context.Set<StudentProfile>().FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null) return BadRequest("Student profile not found.");

            var sessionWishlist = GetSessionWishlist();
            if (sessionWishlist.Any())
            {
                foreach (var courseId in sessionWishlist)
                {
                    var exists = await _context.Set<FavouriteCourse>().AnyAsync(f => f.CourseId == courseId && f.StudentId == student.Id);
                    if (!exists)
                    {
                        _context.Set<FavouriteCourse>().Add(new FavouriteCourse { CourseId = courseId, StudentId = student.Id, AddedAt = DateTime.Now });
                    }
                }
                await _context.SaveChangesAsync();
                HttpContext.Session.Remove("UserWishlist");
            }

            
            var courses = await _context.Set<FavouriteCourse>()
                .Where(f => f.StudentId == student.Id)
                .Include(f => f.Course).ThenInclude(c => c.Instructor).ThenInclude(i => i.User)
                .Select(f => f.Course)
                .ToListAsync();

            return View(courses);
        }

        private List<int> GetSessionWishlist()
        {
            var sessionData = HttpContext.Session.GetString("UserWishlist");
            return sessionData == null ? new List<int>() : JsonSerializer.Deserialize<List<int>>(sessionData);
        }

        private void SetSessionWishlist(List<int> wishlist)
        {
            HttpContext.Session.SetString("UserWishlist", JsonSerializer.Serialize(wishlist));
        }
    }
}