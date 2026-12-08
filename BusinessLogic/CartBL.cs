using System.Text.Json;

namespace EduHub.BusinessLogic
{
    public class CartBL
    {
        private readonly EduHubDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartBL(EduHubDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<(bool success, string message, int count)> AddToCartAsync(int courseId, ClaimsPrincipal user)
        {
            if (user.Identity.IsAuthenticated)
            {
                var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
                var student = await _context.Set<StudentProfile>().FirstOrDefaultAsync(s => s.UserId == userId);
                if (student != null)
                {
                    var alreadyEnrolled = await _context.Set<CourseEnrollment>().AnyAsync(e => e.CourseId == courseId && e.StudentId == student.Id);
                    if (alreadyEnrolled) return (false, "You already own this course!", 0);
                }
            }

            var cart = GetSessionCart();
            if (!cart.Contains(courseId)) cart.Add(courseId);
            SetSessionCart(cart);
            return (true, "Added", cart.Count);
        }

        public void RemoveFromCart(int courseId)
        {
            var cart = GetSessionCart();
            if (cart.Contains(courseId))
            {
                cart.Remove(courseId);
                SetSessionCart(cart);
            }
        }

        public async Task<List<Course>> GetCartCoursesAsync()
        {
            var cartIds = GetSessionCart();
            if (!cartIds.Any()) return new List<Course>();

            return await _context.Courses
                .Where(c => cartIds.Contains(c.Id))
                .Include(c => c.Instructor).ThenInclude(i => i.User)
                .ToListAsync();
        }

        public List<int> GetSessionCart()
        {
            var sessionData = _httpContextAccessor.HttpContext.Session.GetString("UserCart");
            return sessionData == null ? new List<int>() : JsonSerializer.Deserialize<List<int>>(sessionData);
        }

        public void SetSessionCart(List<int> cart)
        {
            _httpContextAccessor.HttpContext.Session.SetString("UserCart", JsonSerializer.Serialize(cart));
        }

        public async Task ProcessCheckoutAsync(ClaimsPrincipal user, string session_id)
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _context.Set<StudentProfile>().FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return;

            var cartIds = GetSessionCart();
            if (cartIds.Any())
            {
                var order = new Order { StudentId = userId, OrderDate = DateTime.Now, PaymentStatus = "Paid", StripeSessionId = session_id };
                decimal total = 0;

                foreach (var courseId in cartIds)
                {
                    var course = await _context.Courses.FindAsync(courseId);
                    if (course != null)
                    {
                        var price = course.DiscountPrice.HasValue && course.DiscountPrice > 0 ? course.DiscountPrice.Value : course.BasePrice;
                        total += price;
                        order.OrderItems.Add(new OrderItem { CourseId = courseId, Price = price });
                    }

                    if (!await _context.Set<CourseEnrollment>().AnyAsync(e => e.CourseId == courseId && e.StudentId == student.Id))
                    {
                        _context.Set<CourseEnrollment>().Add(new CourseEnrollment { CourseId = courseId, StudentId = student.Id, EnrollmentDate = DateTime.Now, ProgressPercentage = 0 });
                    }
                }
                order.TotalAmount = total;
                _context.Set<Order>().Add(order);
                await _context.SaveChangesAsync();
                _httpContextAccessor.HttpContext.Session.Remove("UserCart");
            }
        }
    }
}