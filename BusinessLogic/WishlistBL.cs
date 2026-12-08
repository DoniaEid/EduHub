using System.Text.Json;

namespace EduHub.BusinessLogic
{
    public class WishlistBL
    {
        private readonly EduHubDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public WishlistBL(EduHubDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<int> AddToWishlistAsync(int courseId, ClaimsPrincipal user)
        {
            int newCount = 0;
            if (user.Identity.IsAuthenticated)
            {
                var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
                var student = await _context.Set<StudentProfile>().FirstOrDefaultAsync(s => s.UserId == userId);

                if (student != null)
                {
                    var exists = await _context.Set<FavouriteCourse>().AnyAsync(f => f.CourseId == courseId && f.StudentId == student.Id);
                    if (!exists)
                    {
                        _context.Set<FavouriteCourse>().Add(new FavouriteCourse { CourseId = courseId, StudentId = student.Id, AddedAt = DateTime.Now });
                        await _context.SaveChangesAsync();
                    }
                    newCount = await _context.Set<FavouriteCourse>().CountAsync(f => f.StudentId == student.Id);
                }
            }
            else
            {
                var wishlist = GetSessionWishlist();
                if (!wishlist.Contains(courseId))
                {
                    wishlist.Add(courseId);
                    SetSessionWishlist(wishlist);
                }
                newCount = wishlist.Count;
            }
            return newCount;
        }



        public async Task RemoveFromWishlistAsync(int courseId, ClaimsPrincipal user)
        {
            if (user.Identity?.IsAuthenticated == true)
            {
                var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

                var student = await _context.Set<StudentProfile>()
                    .FirstOrDefaultAsync(s => s.UserId == userId);

                if (student != null)
                {
                    var item = await _context.Set<FavouriteCourse>()
                        .FirstOrDefaultAsync(f =>
                            f.CourseId == courseId && f.StudentId == student.Id);

                    if (item != null)
                    {
                        _context.Set<FavouriteCourse>().Remove(item);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            else
            {
                var wishlist = GetSessionWishlist();

                if (wishlist.Contains(courseId))
                {
                    wishlist.Remove(courseId);
                    SetSessionWishlist(wishlist);
                }
            }
        }

        public async Task<List<int>> GetWishlistIdsAsync(ClaimsPrincipal user)
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _context.Set<StudentProfile>().FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return new List<int>();

            return await _context.Set<FavouriteCourse>()
                .Where(f => f.StudentId == student.Id)
                .Select(f => f.CourseId)
                .ToListAsync();
        }
        public async Task<List<CoursesCardViewModel>> GetWishlistCoursesAsync(ClaimsPrincipal user)
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _context.Set<StudentProfile>().FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return new List<CoursesCardViewModel>();

            var sessionWishlist = GetSessionWishlist();
            if (sessionWishlist.Any())
            {
                foreach (var cId in sessionWishlist)
                {
                    if (!await _context.Set<FavouriteCourse>().AnyAsync(f => f.CourseId == cId && f.StudentId == student.Id))
                    {
                        _context.Set<FavouriteCourse>().Add(new FavouriteCourse { CourseId = cId, StudentId = student.Id, AddedAt = DateTime.Now });
                    }
                }
                await _context.SaveChangesAsync();
                _httpContextAccessor.HttpContext.Session.Remove("UserWishlist");
            }

            return await _context.Set<FavouriteCourse>()
                .Where(f => f.StudentId == student.Id)
                .Select(f => new CoursesCardViewModel
                {
                    Id = f.Course.Id,

                    Category = f.Course.Category.Name,

                    Title = f.Course.Title,

                    NameInstructor = f.Course.Instructor.User.FullName,

                    AverageRate = f.Course.CourseReviews.Any() ? f.Course.CourseReviews.Average(r => r.Rating) : 0,

                    ImageUrl = f.Course.ImageUrl,

                    NumberOfStudents = f.Course.CourseReviews.Count(),

                    NumberOfHours = f.Course.NumberOfHours,

                    Level = f.Course.Level,

                    originalPrice = f.Course.BasePrice,

                    discountedPrice = f.Course.DiscountPrice,

                    Isfree = f.Course.IsFree
                })
                .ToListAsync();
        }
        public List<int> GetWishlistIds(ClaimsPrincipal user)
        {
            return GetSessionWishlist();
        }

        public List<int> GetSessionWishlist()
        {
            var sessionData = _httpContextAccessor.HttpContext.Session.GetString("UserWishlist");
            return sessionData == null ? new List<int>() : JsonSerializer.Deserialize<List<int>>(sessionData);
        }

        public void SetSessionWishlist(List<int> wishlist)
        {
            _httpContextAccessor.HttpContext.Session.SetString("UserWishlist", JsonSerializer.Serialize(wishlist));
        }
    }
}