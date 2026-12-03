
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

                    int Studentid=await accountBL.AddStudentAsync(applicationUser.Id);
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        if (error.Code.StartsWith("Password"))
                        {
                            ModelState.AddModelError("Password", error.Description);
                        }
                        else if (error.Code.StartsWith("Duplicate"))
                        {
                            ModelState.AddModelError("Email", error.Description);
                        }
                        else if (error.Code.StartsWith("Invalid"))
                        {
                            ModelState.AddModelError("Email", error.Description);
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                }

            }
            return View(model);
        }

            [HttpPost]
            public async Task<IActionResult> Login(LoginViewModel model)
            {
                bool result = await accountBL.SignInUser(model);
                if (result)
                {
                   return RedirectToAction("Index", "Home");
                }
                 return View(model);
            }
           
            public async Task<IActionResult> Logout()
            {
                await accountBL.SignOut();
                return RedirectToAction("Index", "Home");
            }


    }
}
