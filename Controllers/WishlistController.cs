using Microsoft.AspNetCore.Authorization;

namespace EduHub.Controllers
{
    public class WishlistController : Controller
    {
        private readonly WishlistBL _wishlistBL;

        public WishlistController(WishlistBL wishlistBL)
        {
            _wishlistBL = wishlistBL;
        }

        public async Task<IActionResult> Add(int id)
        {
            var newCount = await _wishlistBL.AddToWishlistAsync(id, User);
            return Json(new { success = true, count = newCount });
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int Id)
        {
            await _wishlistBL.RemoveFromWishlistAsync(Id, User);
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var courses = await _wishlistBL.GetWishlistCoursesAsync(User);
            return View(courses);
        }

        public async Task<IActionResult> GetCount()
        {
            int count = 0;
            if (User.Identity.IsAuthenticated)
            {
                var ids = await _wishlistBL.GetWishlistIdsAsync(User);
                count = ids.Count;
            }
            else
            {
                count = _wishlistBL.GetSessionWishlist().Count;
            }
            return Json(count);
        }

        public async Task<IActionResult> GetWishlistIds()
        {
            if (User.Identity.IsAuthenticated)
            {
                var ids = await _wishlistBL.GetWishlistIdsAsync(User);
                return Json(ids);
            }
            return Json(_wishlistBL.GetSessionWishlist());
        }
    }
}