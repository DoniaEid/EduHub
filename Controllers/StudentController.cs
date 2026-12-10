
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using EduHub.Models;

namespace EduHub.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly EduHubDbContext _context;

        public StudentController(EduHubDbContext context)
        {
            _context = context;
        }

        // Student Dashboard
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = await _context.Set<StudentProfile>()
                                        .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null)
            {
                return BadRequest("Student profile not found.");
            }

            var myCourses = await _context.Set<EduHub.Models.CourseEnrollment>()
                .Where(e => e.StudentId == student.Id)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Instructor)
                        .ThenInclude(i => i.User)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Sections)
                .ToListAsync();

            return View(myCourses);
        }

        public async Task<IActionResult> Certificates()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = await _context.Set<StudentProfile>()
                                        .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null)
            {
                return BadRequest("Student profile not found.");
            }

            var myCertificates = await _context.Set<Certificate>()
                .Where(c => c.StudentId == student.Id)
                .Include(c => c.Course)
                    .ThenInclude(c => c.Instructor)
                        .ThenInclude(i => i.User)
                .OrderByDescending(c => c.IssuedAt)
                .ToListAsync();

            return View(myCertificates);
        }
    }
}
