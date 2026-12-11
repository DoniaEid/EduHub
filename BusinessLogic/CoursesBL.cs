
namespace EduHub.BusinessLogic
{
    public class CoursesBL
    {
        private readonly EduHubDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CoursesBL(EduHubDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private IQueryable<CoursesCardViewModel> GetCoursesCards(
            IQueryable<Course> courses)
        {
            return courses
                          
                          .Select(c => new CoursesCardViewModel
                            {
                                Id = c.Id,
                                Category = c.Category.Name,
                                Title = c.Title,
                                NameInstructor = c.Instructor.User.FullName,

                                AverageRate = c.CourseReviews.Any()
                                    ? c.CourseReviews.Average(x => x.Rating)
                                    : 0,

                                NumberOfStudents = c.CourseEnrollments.Count(),

                                NumberOfHours = c.NumberOfHours,
                                Level = c.Level,
                                originalPrice = c.BasePrice,
                                discountedPrice = c.DiscountPrice,
                                Isfree = c.IsFree,
                                ImageUrl = c.ImageUrl

                            });
        }

        // Get All Categories
        public Dictionary<Category, int> AllCategories()
        {
            return _context.Category
                .AsNoTracking()
                .Select(c => new
                {
                    Category = c,
                    Count = c.Courses.Count()
                })
                .ToDictionary(x => x.Category, x => x.Count);
        }

        // Get All Levels
        public List<string> AllLevels()
        {
            return _context.Courses
                .AsNoTracking()
                .Select(c => c.Level)
                .Distinct()
                .ToList();
        }

        // Filter Courses
        public List<CoursesCardViewModel> FilterCourses(
       CourseFilterViewModel Filters,
       int page,
       int pageSize,
       out int count)
        {
            IQueryable<Course> Courses = 
                _context.Courses.AsNoTracking().Where(c => c.Status == "Published");
       
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId) && _httpContextAccessor.HttpContext.User.IsInRole("Instructor"))
            {
                Courses = Courses.Where(c => c.Instructor.UserId != userId);
            }

            if (!string.IsNullOrEmpty(Filters.Category))
                Courses = Courses.Where(c =>
                    c.Category.Name == Filters.Category);

            if (!string.IsNullOrEmpty(Filters.Price))
            {
                if (Filters.Price == "Free")
                    Courses = Courses.Where(c => c.IsFree);
                else if (Filters.Price == "Paid")
                    Courses = Courses.Where(c => !c.IsFree);
            }

            if (!string.IsNullOrEmpty(Filters.Level))
                Courses = Courses.Where(c => c.Level == Filters.Level);

            if (Filters.Rating > 0)
                Courses = Courses.Where(c =>
                    c.CourseReviews.Any() &&
                    c.CourseReviews.Average(r => r.Rating) >= Filters.Rating);

            if (!string.IsNullOrEmpty(Filters.Title))
                Courses = Courses.Where(c =>
                    c.Title.Contains(Filters.Title));

            count = Courses.Count();

            return GetCoursesCards(Courses)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        // Sort Courses
        public List<CoursesCardViewModel> SortCourses(
            List<CoursesCardViewModel> displayedCourses,
            string sortType)
        {
            displayedCourses ??= new List<CoursesCardViewModel>();

            if (sortType == "price-asc")
            {
                return displayedCourses
                    .OrderBy(c => c.Isfree ? 0 :
                        (c.discountedPrice > 0 &&
                         c.discountedPrice < c.originalPrice
                            ? c.discountedPrice
                            : c.originalPrice))
                    .ToList();
            }

            else if (sortType == "price-desc")
            {
                return displayedCourses
                    .OrderByDescending(c => c.Isfree ? 0 :
                        (c.discountedPrice > 0 &&
                         c.discountedPrice < c.originalPrice
                            ? c.discountedPrice
                            : c.originalPrice))
                    .ToList();
            }

            else if (sortType == "rating")
            {
                return displayedCourses
                    .OrderByDescending(c => c.AverageRate)
                    .ToList();
            }

            return displayedCourses;
        }

        // Get Free Courses
        public List<CoursesCardViewModel> GetFreeCourses()
        {

            return GetCoursesCards(
                _context.Courses
                    .AsNoTracking()
                    .Where(c => c.IsFree && c.Status == "Published")

            ).ToList();


        }

        // Get Bestselling Courses
        public List<CoursesCardViewModel> GetBestsellingCourses()
        {
            return GetCoursesCards(
                _context.Courses
                    .AsNoTracking()
                    .Where(c => c.Status == "Published")
                    .OrderByDescending(c => c.CourseEnrollments.Count())
                    .Take(6)
            ).ToList();
        }
    }
}
