using Stripe.Checkout;

namespace EduHub.Controllers
{
    public class CartController : Controller
    {
        private readonly CartBL _cartBL;

        public CartController(CartBL cartBL)
        {
            _cartBL = cartBL;
        }

        public async Task<IActionResult> Add(int id)
        {
            var result = await _cartBL.AddToCartAsync(id, User);
            return Json(new { success = result.success, message = result.message, count = result.count });
        }

        public IActionResult Remove(int id)
        {
            _cartBL.RemoveFromCart(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _cartBL.GetCartCoursesAsync();
            return View(courses);
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            if (!User.Identity.IsAuthenticated) return RedirectToAction("Login", "Account");

            var courses = await _cartBL.GetCartCoursesAsync();
            if (courses == null || courses.Count == 0) return RedirectToAction("Index");

            return View(courses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCheckoutSession()
        {
            var courses = await _cartBL.GetCartCoursesAsync();
            if (courses == null || courses.Count == 0) return RedirectToAction("Index");

            var lineItems = new List<SessionLineItemOptions>();
            foreach (var course in courses)
            {
                var price = course.DiscountPrice.HasValue && course.DiscountPrice > 0 ? course.DiscountPrice.Value : course.BasePrice;
                lineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "usd",
                        UnitAmount = (long)(price * 100), 
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = course.Title,
                        },
                    },
                    Quantity = 1,
                });
            }

            var options = new SessionCreateOptions
            {
                LineItems = lineItems,
                Mode = "payment",
                SuccessUrl = Url.Action("CheckoutSuccess", "Cart", null, Request.Scheme) + "?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = Url.Action("Index", "Cart", null, Request.Scheme),
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            return Redirect(session.Url);
        }

        [HttpGet]
        public async Task<IActionResult> CheckoutSuccess(string session_id)
        {
            if (!User.Identity.IsAuthenticated) return RedirectToAction("Login", "Account");

            await _cartBL.ProcessCheckoutAsync(User, session_id);

            return View();
        }

        public IActionResult GetCount()
        {
            return Json(_cartBL.GetSessionCart().Count);
        }

        public IActionResult GetCartIds()
        {
            return Json(_cartBL.GetSessionCart());
        }
    }
}