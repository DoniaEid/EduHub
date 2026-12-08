
namespace EduHub.ApplicationDBContext
{
    public class EduHubDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<FavouriteCourse> FavouriteCourses { get; set; }
        public DbSet<CourseEnrollment> CourseEnrollments { get; set; }
        public DbSet<StudentProfile> StudentProfile { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public EduHubDbContext(
            DbContextOptions<EduHubDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<LessonProgress>()
            .HasOne(lp => lp.Lesson)
            .WithMany(l => l.LessonProgresses)
            .HasForeignKey(lp => lp.LessonId)
            .OnDelete(DeleteBehavior.NoAction);



            modelBuilder.Entity<CourseEnrollment>()
            .HasOne(e => e.Student)
            .WithMany(s => s.CourseEnrollments)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<FavouriteCourse>()
            .HasOne(f => f.Student)
            .WithMany(s => s.FavouriteCourses)
            .HasForeignKey(f => f.StudentId)
            .OnDelete(DeleteBehavior.NoAction);




            modelBuilder.Entity<ReviewCourse>()
            .HasOne(r => r.Student)
            .WithMany(s => s.CourseReviews)
            .HasForeignKey(r => r.StudentId)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Course>()
                        .HasIndex(c => c.Title);


            modelBuilder.Entity<Course>()
                      .HasIndex(c =>c.CategoryId);



        }






    }
}
