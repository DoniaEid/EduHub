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

        public async Task EnsureDefaultAdminExistsAsync()
        {
            string[] roles = { "Admin", "Instructor", "Student" };
            foreach (var role in roles)
            {
                if (!await Role.RoleExistsAsync(role))
                {
                    await Role.CreateAsync(new IdentityRole(role));
                }
            }

            var existingAdmins = await User.GetUsersInRoleAsync("Admin");
            if (existingAdmins == null || existingAdmins.Count == 0)
            {
                var defaultEmail = "admin@eduhub.com";
                var adminUser = await User.FindByEmailAsync(defaultEmail);
                if (adminUser == null)
                {
                    adminUser = new ApplicationUser
                    {
                        FullName = "EduHub Administrator",
                        UserName = "admin",
                        Email = defaultEmail,
                        EmailConfirmed = true
                    };
                    var createResult = await User.CreateAsync(adminUser, "Admin@123");
                    if (createResult.Succeeded)
                    {
                        await User.AddToRoleAsync(adminUser, "Admin");
                    }
                }
                else if (!await User.IsInRoleAsync(adminUser, "Admin"))
                {
                    await User.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        public async Task<bool> IsAdminAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            var user = await User.FindByEmailAsync(email.Trim());
            return user != null && await User.IsInRoleAsync(user, "Admin");
        }

        public async Task<string> SignInUser(LoginViewModel model)
        {
            await EnsureDefaultAdminExistsAsync();

            var user = await User.FindByEmailAsync(model.Email);

            if (user == null)
                return "NotFound";

            var result = await SignInManager.CheckPasswordSignInAsync(
                user,
                model.Password,
                lockoutOnFailure: false
            );

            if (result.IsLockedOut)
                return "LockedOut";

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
