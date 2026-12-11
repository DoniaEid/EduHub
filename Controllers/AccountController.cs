
namespace EduHub.Controllers
{
    public class AccountController : Controller
    {

        AccountBL accountBL;
        public AccountController(AccountBL accountBL)
        {
            this.accountBL = accountBL;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser applicationUser=new ApplicationUser
                {
                    Email = model.Email,
                    FullName = model.FullName,
                    UserName = model.FullName.Trim().Split(' ')[0]

                };

               var result = await accountBL.CreateAccountAsync(applicationUser, model.Password);

                if (result.Succeeded)
                {

                    int Studentid = await accountBL.AddStudentAsync(applicationUser.Id);
                    LoginViewModel loginViewModel = new LoginViewModel
                    {
                        Email = model.Email,
                        Password = model.Password
                    };

                    return View("Login", loginViewModel);
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);

                    }
                }
             }
             
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await accountBL.SignInUser(model);

            if (result == "Success")
            {
                if (await accountBL.IsAdminAsync(model.Email))
                    return RedirectToAction("Index", "Admin");

                return RedirectToAction("Index", "Home");
            }

            if (result == "NotFound")
                ModelState.AddModelError("", "User does not exist.");

            else if (result == "LockedOut")
                ModelState.AddModelError("", "This account has been suspended.");

            else if (result == "InvalidPassword")
                ModelState.AddModelError("", "Incorrect password.");

            return View(model);
        }

        public async Task<IActionResult> Logout()
            {
                 HttpContext.Session.Remove("UserCart");
                 HttpContext.Session.Remove("UserWishlist");

                 await accountBL.SignOut();
                return RedirectToAction("Index", "Home");
            }


    }
}
