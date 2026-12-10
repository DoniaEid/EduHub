using EduHub.Services;

namespace EduHub.ViewModels
{
    public class AdminDashboardViewModel
    {
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public decimal PlatformNetCommission { get; set; }
        public decimal CommissionPercent { get; set; }
        public int TotalOrders { get; set; }
        public int TotalUsers { get; set; }
        public int TotalStudents { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalAdmins { get; set; }
        public int TotalCourses { get; set; }
        public int ApprovedCourses { get; set; }
        public int PendingCoursesCount { get; set; }
        public int RejectedCoursesCount { get; set; }
        public int TotalEnrollments { get; set; }
        public int CompletedEnrollments { get; set; }
        public double AverageCompletionRate { get; set; }
        public int TotalCertificates { get; set; }
        public double AveragePlatformRating { get; set; }
        public int TotalCategories { get; set; }
        public int TotalTags { get; set; }

        public List<AdminCourseItemViewModel> PendingCourses { get; set; } = new();
        public List<AdminOrderSummaryViewModel> RecentOrders { get; set; } = new();
        public List<AdminCoursePerformanceViewModel> TopCourses { get; set; } = new();
        public List<AdminAuditLog> RecentLogs { get; set; } = new();
        public AdminAnalyticsViewModel Analytics { get; set; } = new();
    }

    public class AdminUsersPageViewModel
    {
        public string? Search { get; set; }
        public string RoleFilter { get; set; } = "All";
        public string StatusFilter { get; set; } = "All";
        public int TotalUsers { get; set; }
        public int StudentsCount { get; set; }
        public int InstructorsCount { get; set; }
        public int AdminsCount { get; set; }
        public int LockedUsersCount { get; set; }
        public List<AdminUserItemViewModel> Users { get; set; } = new();
    }

    public class AdminUserItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? ProfileImage { get; set; }
        public List<string> Roles { get; set; } = new();
        public bool IsLocked { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
        public bool HasStudentProfile { get; set; }
        public bool HasInstructorProfile { get; set; }
        public string? Expertise { get; set; }
        public string? University { get; set; }
        public int EnrollmentsCount { get; set; }
        public int CoursesCreatedCount { get; set; }
        public int CertificatesCount { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class AdminUserDetailsViewModel
    {
        public AdminUserItemViewModel User { get; set; } = new();
        public string? Bio { get; set; }
        public int? YearsOfExperience { get; set; }
        public string? LinkedIn { get; set; }
        public string? EducationLevel { get; set; }
        public List<string> EnrolledCourseTitles { get; set; } = new();
        public List<string> TaughtCourseTitles { get; set; } = new();
        public List<AdminOrderSummaryViewModel> Orders { get; set; } = new();
    }

    public class AdminCreateUserRequest
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Student";

        public string? Expertise { get; set; }
        public string? Bio { get; set; }
        public string? University { get; set; }
    }

    public class AdminCoursesPageViewModel
    {
        public string? Search { get; set; }
        public string StatusFilter { get; set; } = "All";
        public int? CategoryId { get; set; }
        public int TotalCount { get; set; }
        public int ApprovedCount { get; set; }
        public int PendingCount { get; set; }
        public int ChangesRequestedCount { get; set; }
        public int RejectedCount { get; set; }
        public List<Category> Categories { get; set; } = new();
        public List<AdminTag> AllTags { get; set; } = new();
        public List<AdminCourseItemViewModel> Courses { get; set; } = new();
    }

    public class AdminCourseItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public string InstructorEmail { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public bool IsFree { get; set; }
        public decimal NumberOfHours { get; set; }
        public int SectionsCount { get; set; }
        public int LessonsCount { get; set; }
        public int EnrollmentsCount { get; set; }
        public double AverageRating { get; set; }
        public int ReviewsCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public double AverageCompletion { get; set; }
        public string ApprovalStatus { get; set; } = CourseApprovalStatuses.Approved;
        public string? ReviewNotes { get; set; }
        public string? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public bool IsFeatured { get; set; }
        public List<AdminTag> Tags { get; set; } = new();
    }

    public class AdminCoursePreviewViewModel
    {
        public AdminCourseItemViewModel Course { get; set; } = new();
        public List<string> LearningOutcomes { get; set; } = new();
        public List<AdminSectionPreviewViewModel> Sections { get; set; } = new();
    }

    public class AdminSectionPreviewViewModel
    {
        public string Title { get; set; } = string.Empty;
        public int Order { get; set; }
        public List<AdminLessonPreviewViewModel> Lessons { get; set; } = new();
    }

    public class AdminLessonPreviewViewModel
    {
        public string Title { get; set; } = string.Empty;
        public double DurationInSeconds { get; set; }
        public bool IsPreview { get; set; }
    }

    public class AdminCategoriesPageViewModel
    {
        public List<AdminCategoryItemViewModel> Categories { get; set; } = new();
        public List<AdminTagItemViewModel> Tags { get; set; } = new();
    }

    public class AdminCategoryItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int CoursesCount { get; set; }
        public int EnrollmentsCount { get; set; }
        public decimal Revenue { get; set; }
    }

    public class AdminTagItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Color { get; set; } = "#4F46E5";
        public int CoursesCount { get; set; }
    }

    public class AdminSalesReportViewModel
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? StatusFilter { get; set; }
        public string? Search { get; set; }

        public decimal GrossRevenue { get; set; }
        public decimal PlatformCommission { get; set; }
        public decimal InstructorPayouts { get; set; }
        public decimal CommissionPercent { get; set; }
        public int TotalOrders { get; set; }
        public int PaidOrdersCount { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int TotalPaidCoursesSold { get; set; }
        public int TotalFreeEnrollments { get; set; }

        public List<AdminOrderSummaryViewModel> Orders { get; set; } = new();
        public List<AdminCategoryRevenueViewModel> RevenueByCategory { get; set; } = new();
        public List<AdminInstructorEarningViewModel> InstructorEarnings { get; set; } = new();
    }

    public class AdminOrderSummaryViewModel
    {
        public int OrderId { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public string StripeSessionId { get; set; } = string.Empty;
        public List<AdminOrderItemDetailViewModel> Items { get; set; } = new();
    }

    public class AdminOrderItemDetailViewModel
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class AdminCategoryRevenueViewModel
    {
        public string CategoryName { get; set; } = string.Empty;
        public int CoursesCount { get; set; }
        public int EnrollmentsCount { get; set; }
        public decimal Revenue { get; set; }
    }

    public class AdminCoursePerformanceViewModel
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string InstructorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int EnrollmentsCount { get; set; }
        public int SalesCount { get; set; }
        public decimal Revenue { get; set; }
        public double AverageCompletion { get; set; }
        public double AverageRating { get; set; }
    }

    public class AdminInstructorEarningViewModel
    {
        public int InstructorId { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public string InstructorEmail { get; set; } = string.Empty;
        public string Expertise { get; set; } = string.Empty;
        public int CoursesCount { get; set; }
        public int StudentsCount { get; set; }
        public decimal GrossRevenue { get; set; }
        public decimal PlatformFee { get; set; }
        public decimal NetEarnings { get; set; }
    }

    public class AdminAnalyticsViewModel
    {
        // 1. Best-selling courses
        public List<string> BestSellingCourseLabels { get; set; } = new();
        public List<int> BestSellingCourseEnrollments { get; set; } = new();
        public List<decimal> BestSellingCourseRevenues { get; set; } = new();

        // 2. Course completion rates
        public List<string> CompletionCourseLabels { get; set; } = new();
        public List<double> CompletionCourseRates { get; set; } = new();
        public int CompletedEnrollmentsCount { get; set; }
        public int InProgressEnrollmentsCount { get; set; }
        public int NotStartedEnrollmentsCount { get; set; }

        // 3. Instructor earnings
        public List<string> InstructorLabels { get; set; } = new();
        public List<decimal> InstructorGrossRevenues { get; set; } = new();
        public List<decimal> InstructorNetEarnings { get; set; } = new();

        // 4. Student engagement metrics
        public int TotalEnrollmentsCount { get; set; }
        public int CompletedLessonsCount { get; set; }
        public int ActiveLessonProgressCount { get; set; }
        public int NotesCount { get; set; }
        public int ReviewsCount { get; set; }
        public int CertificatesCount { get; set; }
        public int WishlistSavesCount { get; set; }

        // 5. Revenue trends over time
        public List<string> RevenueTrendLabels { get; set; } = new();
        public List<decimal> RevenueTrendValues { get; set; } = new();
        public List<int> RevenueTrendOrderCounts { get; set; } = new();

        // Supporting tables
        public List<AdminCoursePerformanceViewModel> TopCourses { get; set; } = new();
        public List<AdminInstructorEarningViewModel> TopInstructors { get; set; } = new();
    }

    public class AdminCertificatesPageViewModel
    {
        public string? Search { get; set; }
        public int TotalCertificates { get; set; }
        public int UniqueStudents { get; set; }
        public int UniqueCourses { get; set; }
        public List<AdminCertificateItemViewModel> Certificates { get; set; } = new();
    }

    public class AdminCertificateItemViewModel
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string InstructorName { get; set; } = string.Empty;
        public string CredentialId { get; set; } = string.Empty;
        public string? CertificateUrl { get; set; }
        public DateTime IssuedAt { get; set; }
    }

    public class AdminSettingsViewModel
    {
        public PlatformSettings Settings { get; set; } = new();
        public List<AdminAuditLog> AuditLogs { get; set; } = new();
        public bool DatabaseConnected { get; set; }
        public bool StripeConfigured { get; set; }
        public bool CertifierConfigured { get; set; }
        public string EnvironmentName { get; set; } = string.Empty;
        public int TotalDatabaseTablesChecked { get; set; }
    }
}
