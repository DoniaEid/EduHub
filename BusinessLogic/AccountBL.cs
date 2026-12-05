namespace EduHub.BusinessLogic
{
    public class AccountBL
    {
        UserManager<ApplicationUser> User;
        RoleManager<IdentityRole> Role;
        EduHubDbContext _Context;
        SignInManager<ApplicationUser> SignInManager;
        public AccountBL(UserManager<ApplicationUser> user, SignInManager<ApplicationUser> signInManager, EduHubDbContext _Context, RoleManager<IdentityRole> Role)
        {
            this._Context = _Context;
            this.User = user;
            this.SignInManager = signInManager;
            this.Role = Role;
        }


       

        public async Task<IdentityResult> CreateAccountAsync(ApplicationUser applicationUser,string password)
        {

            var result = await User.CreateAsync(applicationUser, password);

            if (result.Succeeded)
            {
                await User.AddToRoleAsync(applicationUser, "Student");
            }
            return result;
        }

        public async Task<int> AddStudentAsync(string id)
        {

            var result=await _Context.AddAsync(new StudentProfile { UserId = id });
            await _Context.SaveChangesAsync();
            return result.Entity.Id;
        }

        public async Task<string> SignInUser(LoginViewModel model)
        {
            var user = await User.FindByEmailAsync(model.Email);

            if (user == null)
                return "NotFound";

            var result = await SignInManager.CheckPasswordSignInAsync(
                user,
                model.Password,
                lockoutOnFailure: false
            );

            if (!result.Succeeded)
                return "InvalidPassword";

            var claims = new List<Claim>
    {
        new Claim("FullName", user.FullName ?? "")
    };

            await SignInManager.SignInWithClaimsAsync(
                user,
                isPersistent: model.RememberMe,
                claims
            );

            return "Success";
        }
        public async Task<bool> SignOut()
        {
            await SignInManager.SignOutAsync();
            return true;
        }
    }
}
