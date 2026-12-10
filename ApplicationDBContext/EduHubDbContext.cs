
using Stripe.V2.Core.Accounts;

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
        public DbSet<Section> Section { get; set; }

        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<LessonProgress> LessonProgress { get; set; }
        public DbSet<Notes> Notes { get; set; }
        public DbSet<CourseAnnouncement> CourseAnnouncements { get; set; }
        public DbSet<Certificate> Certificate{ get; set; }

        public DbSet<Lesson> Lesson{ get; set; }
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

            modelBuilder.Entity<LessonProgress>()
                        .HasIndex(lp => new { lp.EnrollmentId, lp.LessonId })
                        .IsUnique();
            modelBuilder.Entity<CourseEnrollment>()
             .ToTable("CourseEnrollments", "dbo");

            modelBuilder.Entity<Notes>()
                .HasOne(n => n.Student)
                .WithMany(s => s.Notes)
                .HasForeignKey(n => n.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CourseAnnouncement>()
                .HasOne(ca => ca.Lesson)
                .WithMany(l => l.CourseAnnouncements)
                .HasForeignKey(ca => ca.LessonId)
                .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Certificate>()
                         .HasOne(c => c.Student)
                         .WithMany(s => s.Certificates)
                         .HasForeignKey(c => c.StudentId)
                         .OnDelete(DeleteBehavior.Cascade);



     

        }









    }
}
