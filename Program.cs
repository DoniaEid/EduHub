
using EduHub.Services;
using Stripe;

namespace EduHub
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddHttpClient();

            StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddHttpContextAccessor();
 

            // DbContext
            builder.Services.AddDbContext<EduHubDbContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DBConnection"));
            });

            // Identity
            builder.Services
                .AddIdentity<ApplicationUser, IdentityRole>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                })
                .AddEntityFrameworkStores<EduHubDbContext>();

            // Cache
            builder.Services.AddDistributedMemoryCache();

            // Business Logic
            builder.Services.AddScoped<CoursesBL>();
            builder.Services.AddScoped<AccountBL>();
            builder.Services.AddScoped<CartBL>();
            builder.Services.AddScoped<WishlistBL>();
            builder.Services.AddScoped<CourseBL>();
            builder.Services.AddScoped<QuizBL>();
            builder.Services.AddScoped<InstructorBL>();


            // Session
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            builder.Services.AddHttpClient("Certifier", client =>
            {
                client.BaseAddress = new Uri(
                    builder.Configuration["Certifier:BaseUrl"]!);

                client.DefaultRequestHeaders.Add(
                    "Certifier-Version", "2022-10-26");
            });
            builder.Services.AddScoped<CertificatePdfService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            // Serve static files (including course videos)
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            // Authentication & Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
