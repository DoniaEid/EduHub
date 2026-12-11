using EduHub.Services;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Text;

namespace EduHub.BusinessLogic
{
    public class AdminBL
    {
        private readonly EduHubDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly AdminMetadataStore _metadataStore;

        public AdminBL(
            EduHubDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _environment = environment;
            _metadataStore = new AdminMetadataStore(environment);
        }

        public async Task EnsureAdminSeededAsync()
        {
            string[] roles = { "Admin", "Instructor", "Student" };
            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var existingAdmins = await _userManager.GetUsersInRoleAsync("Admin");
            if (existingAdmins == null || existingAdmins.Count == 0)
            {
                var defaultAdminEmail = "admin@eduhub.com";
                var adminUser = await _userManager.FindByEmailAsync(defaultAdminEmail);
                if (adminUser == null)
                {
                    adminUser = new ApplicationUser
                    {
                        FullName = "EduHub Administrator",
                        UserName = "admin",
                        Email = defaultAdminEmail,
                        EmailConfirmed = true
                    };
                    var createResult = await _userManager.CreateAsync(adminUser, "Admin@123");
                    if (createResult.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(adminUser, "Admin");
                    }
                }
                else if (!await _userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        public PlatformSettings GetPlatformSettings()
        {
            return _metadataStore.Load().Settings;
        }

        public async Task<AdminDashboardViewModel> GetDashboardAsync()
        {
            var meta = _metadataStore.Load();
            var settings = meta.Settings;

            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Course)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var paidOrders = orders.Where(o => IsPaidOrder(o.PaymentStatus)).ToList();
            var totalRevenue = paidOrders.Sum(o => o.TotalAmount);
            var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            var monthlyRevenue = paidOrders
                .Where(o => o.OrderDate >= monthStart)
                .Sum(o => o.TotalAmount);

            var allUsers = await _userManager.Users.AsNoTracking().ToListAsync();
            var studentUsers = await _userManager.GetUsersInRoleAsync("Student");
            var instructorUsers = await _userManager.GetUsersInRoleAsync("Instructor");
            var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");

            var courses = await GetCoursesInternalAsync(meta);
            var enrollments = await _context.CourseEnrollments.AsNoTracking().ToListAsync();
            var certificatesCount = await _context.Certificate.AsNoTracking().CountAsync();
            var categoriesCount = await _context.Category.AsNoTracking().CountAsync();
            var reviews = await _context.Set<ReviewCourse>().AsNoTracking().ToListAsync();

            var userLookup = allUsers.ToDictionary(u => u.Id, u => u);
            var recentOrders = orders.Take(8).Select(o =>
            {
                userLookup.TryGetValue(o.StudentId, out var buyer);
                return new AdminOrderSummaryViewModel
                {
                    OrderId = o.Id,
                    StudentId = o.StudentId,
                    StudentName = buyer?.FullName ?? "Student User",
                    StudentEmail = buyer?.Email ?? o.StudentId,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    PaymentStatus = o.PaymentStatus,
                    StripeSessionId = o.StripeSessionId,
                    Items = o.OrderItems.Select(oi => new AdminOrderItemDetailViewModel
                    {
                        CourseId = oi.CourseId,
                        CourseTitle = oi.Course?.Title ?? $"Course #{oi.CourseId}",
                        Price = oi.Price
                    }).ToList()
                };
            }).ToList();

            var analytics = await GetAnalyticsAsync();

            return new AdminDashboardViewModel
            {
                TotalRevenue = totalRevenue,
                MonthlyRevenue = monthlyRevenue,
                PlatformNetCommission = Math.Round(totalRevenue * (settings.PlatformCommissionPercent / 100m), 2),
                CommissionPercent = settings.PlatformCommissionPercent,
                TotalOrders = orders.Count,
                TotalUsers = allUsers.Count,
                TotalStudents = studentUsers.Count,
                TotalInstructors = instructorUsers.Count,
                TotalAdmins = adminUsers.Count,
                TotalCourses = courses.Count,
                ApprovedCourses = courses.Count(c => c.ApprovalStatus == CourseApprovalStatuses.Approved),
                PendingCoursesCount = courses.Count(c => c.ApprovalStatus == CourseApprovalStatuses.Pending),
                RejectedCoursesCount = courses.Count(c => c.ApprovalStatus == CourseApprovalStatuses.Rejected),
                TotalEnrollments = enrollments.Count,
                CompletedEnrollments = enrollments.Count(e => e.ProgressPercentage >= 100 || e.CompletionDate != null),
                AverageCompletionRate = enrollments.Any()
                    ? Math.Round(enrollments.Average(e => e.ProgressPercentage), 1)
                    : 0,
                TotalCertificates = certificatesCount,
                AveragePlatformRating = reviews.Any()
                    ? Math.Round(reviews.Average(r => r.Rating), 2)
                    : 0,
                TotalCategories = categoriesCount,
                TotalTags = meta.Tags.Count,
                PendingCourses = courses
                    .Where(c => c.ApprovalStatus == CourseApprovalStatuses.Pending || c.ApprovalStatus == CourseApprovalStatuses.ChangesRequested)
                    .Take(6)
                    .ToList(),
                RecentOrders = recentOrders,
                TopCourses = analytics.TopCourses.Take(5).ToList(),
                RecentLogs = meta.AuditLogs.Take(8).ToList(),
                Analytics = analytics
            };
        }

        // ==================== USER MANAGEMENT ====================

        public async Task<AdminUsersPageViewModel> GetUsersAsync(string? search, string? roleFilter, string? statusFilter)
        {
            roleFilter = string.IsNullOrWhiteSpace(roleFilter) ? "All" : roleFilter;
            statusFilter = string.IsNullOrWhiteSpace(statusFilter) ? "All" : statusFilter;

            var users = await _userManager.Users
                .AsNoTracking()
                .Include(u => u.StudentProfile)
                    .ThenInclude(sp => sp!.CourseEnrollments)
                .Include(u => u.StudentProfile)
                    .ThenInclude(sp => sp!.Certificates)
                .Include(u => u.InstructorProfile)
                    .ThenInclude(ip => ip!.Courses)
                .ToListAsync();

            var ordersByUser = await _context.Orders
                .AsNoTracking()
                .Where(o => o.PaymentStatus == "Paid" || o.PaymentStatus == "Completed" || o.PaymentStatus == "paid")
                .GroupBy(o => o.StudentId)
                .Select(g => new { UserId = g.Key, Total = g.Sum(x => x.TotalAmount) })
                .ToDictionaryAsync(x => x.UserId, x => x.Total);

            var items = new List<AdminUserItemViewModel>();
            int studentsCount = 0, instructorsCount = 0, adminsCount = 0, lockedCount = 0;

            foreach (var u in users)
            {
                var roles = (await _userManager.GetRolesAsync(u)).ToList();
                var isLocked = u.LockoutEnabled && u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.UtcNow;

                if (roles.Contains("Student")) studentsCount++;
                if (roles.Contains("Instructor")) instructorsCount++;
                if (roles.Contains("Admin")) adminsCount++;
                if (isLocked) lockedCount++;

                ordersByUser.TryGetValue(u.Id, out var spent);

                items.Add(new AdminUserItemViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email ?? string.Empty,
                    UserName = u.UserName,
                    ProfileImage = u.ProfileImage,
                    Roles = roles,
                    IsLocked = isLocked,
                    LockoutEnd = u.LockoutEnd,
                    HasStudentProfile = u.StudentProfile != null,
                    HasInstructorProfile = u.InstructorProfile != null,
                    Expertise = u.InstructorProfile?.Expertise,
                    University = u.StudentProfile?.University,
                    EnrollmentsCount = u.StudentProfile?.CourseEnrollments?.Count ?? 0,
                    CoursesCreatedCount = u.InstructorProfile?.Courses?.Count ?? 0,
                    CertificatesCount = u.StudentProfile?.Certificates?.Count ?? 0,
                    TotalSpent = spent
                });
            }

            IEnumerable<AdminUserItemViewModel> filtered = items;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                filtered = filtered.Where(u =>
                    u.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (u.UserName?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            if (!string.Equals(roleFilter, "All", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(u => u.Roles.Any(r => r.Equals(roleFilter, StringComparison.OrdinalIgnoreCase)));
            }

            if (statusFilter.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(u => !u.IsLocked);
            }
            else if (statusFilter.Equals("Locked", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(u => u.IsLocked);
            }

            return new AdminUsersPageViewModel
            {
                Search = search,
                RoleFilter = roleFilter,
                StatusFilter = statusFilter,
                TotalUsers = items.Count,
                StudentsCount = studentsCount,
                InstructorsCount = instructorsCount,
                AdminsCount = adminsCount,
                LockedUsersCount = lockedCount,
                Users = filtered.OrderByDescending(u => u.Roles.Contains("Admin"))
                                .ThenBy(u => u.FullName)
                                .ToList()
            };
        }

        public async Task<AdminUserDetailsViewModel?> GetUserDetailsAsync(string userId)
        {
            var user = await _userManager.Users
                .AsNoTracking()
                .Include(u => u.StudentProfile)
                    .ThenInclude(sp => sp!.CourseEnrollments)
                        .ThenInclude(e => e.Course)
                .Include(u => u.StudentProfile)
                    .ThenInclude(sp => sp!.Certificates)
                .Include(u => u.InstructorProfile)
                    .ThenInclude(ip => ip!.Courses)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return null;

            var roles = (await _userManager.GetRolesAsync(user)).ToList();
            var isLocked = user.LockoutEnabled && user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;

            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Course)
                .Where(o => o.StudentId == user.Id)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var item = new AdminUserItemViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                UserName = user.UserName,
                ProfileImage = user.ProfileImage,
                Roles = roles,
                IsLocked = isLocked,
                LockoutEnd = user.LockoutEnd,
                HasStudentProfile = user.StudentProfile != null,
                HasInstructorProfile = user.InstructorProfile != null,
                Expertise = user.InstructorProfile?.Expertise,
                University = user.StudentProfile?.University,
                EnrollmentsCount = user.StudentProfile?.CourseEnrollments?.Count ?? 0,
                CoursesCreatedCount = user.InstructorProfile?.Courses?.Count ?? 0,
                CertificatesCount = user.StudentProfile?.Certificates?.Count ?? 0,
                TotalSpent = orders.Where(o => IsPaidOrder(o.PaymentStatus)).Sum(o => o.TotalAmount)
            };

            return new AdminUserDetailsViewModel
            {
                User = item,
                Bio = user.InstructorProfile?.Bio,
                YearsOfExperience = user.InstructorProfile?.YearsOfExperience,
                LinkedIn = user.InstructorProfile?.LinkedIn,
                EducationLevel = user.StudentProfile?.EducationLevel,
                EnrolledCourseTitles = user.StudentProfile?.CourseEnrollments?
                    .Select(e => $"{e.Course?.Title ?? "Course"} ({Math.Round(e.ProgressPercentage)}%)")
                    .ToList() ?? new List<string>(),
                TaughtCourseTitles = user.InstructorProfile?.Courses?
                    .Select(c => c.Title)
                    .ToList() ?? new List<string>(),
                Orders = orders.Select(o => new AdminOrderSummaryViewModel
                {
                    OrderId = o.Id,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    PaymentStatus = o.PaymentStatus,
                    StripeSessionId = o.StripeSessionId,
                    Items = o.OrderItems.Select(oi => new AdminOrderItemDetailViewModel
                    {
                        CourseId = oi.CourseId,
                        CourseTitle = oi.Course?.Title ?? $"Course #{oi.CourseId}",
                        Price = oi.Price
                    }).ToList()
                }).ToList()
            };
        }

        public async Task<(bool success, string message)> CreateUserAsync(AdminCreateUserRequest request, string adminEmail)
        {
            await EnsureAdminSeededAsync();

            var existing = await _userManager.FindByEmailAsync(request.Email);
            if (existing != null)
                return (false, "A user with this email already exists.");

            var baseUserName = request.Email.Split('@')[0];
            var uniqueUserName = baseUserName;
            int suffix = 1;
            while (await _userManager.FindByNameAsync(uniqueUserName) != null)
            {
                uniqueUserName = $"{baseUserName}{suffix++}";
            }

            var newUser = new ApplicationUser
            {
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                UserName = uniqueUserName,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(newUser, request.Password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join(" ", createResult.Errors.Select(e => e.Description));
                return (false, errors);
            }

            var role = new[] { "Student", "Instructor", "Admin" }.Contains(request.Role)
                ? request.Role
                : "Student";

            await _userManager.AddToRoleAsync(newUser, role);

            if (role == "Student")
            {
                _context.StudentProfile.Add(new StudentProfile
                {
                    UserId = newUser.Id,
                    University = request.University
                });
                await _context.SaveChangesAsync();
            }
            else if (role == "Instructor")
            {
                _context.Set<InstructorProfile>().Add(new InstructorProfile
                {
                    UserId = newUser.Id,
                    Bio = string.IsNullOrWhiteSpace(request.Bio) ? "EduHub Instructor" : request.Bio.Trim(),
                    Expertise = string.IsNullOrWhiteSpace(request.Expertise) ? "Software & Technology" : request.Expertise.Trim(),
                    YearsOfExperience = 3
                });
                await _context.SaveChangesAsync();
            }

            _metadataStore.AddAuditLog(adminEmail, "Create User", newUser.Email ?? newUser.FullName, $"Role: {role}");
            return (true, $"User '{newUser.FullName}' created as {role}.");
        }

        public async Task<(bool success, string message)> UpdateUserRolesAsync(string userId, List<string> selectedRoles, string currentAdminId, string adminEmail)
        {
            await EnsureAdminSeededAsync();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return (false, "User not found.");

            selectedRoles ??= new List<string>();
            var allowedRoles = new[] { "Student", "Instructor", "Admin" };
            var targetRoles = selectedRoles.Where(r => allowedRoles.Contains(r)).Distinct().ToList();
            if (targetRoles.Count == 0)
                return (false, "User must have at least one role.");

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (user.Id == currentAdminId && !targetRoles.Contains("Admin"))
                return (false, "You cannot remove your own Admin role.");

            var toRemove = currentRoles.Except(targetRoles).ToList();
            var toAdd = targetRoles.Except(currentRoles).ToList();

            if (toRemove.Any())
                await _userManager.RemoveFromRolesAsync(user, toRemove);

            if (toAdd.Any())
                await _userManager.AddToRolesAsync(user, toAdd);

            if (targetRoles.Contains("Student"))
            {
                var hasStudent = await _context.StudentProfile.AnyAsync(s => s.UserId == user.Id);
                if (!hasStudent)
                {
                    _context.StudentProfile.Add(new StudentProfile { UserId = user.Id });
                    await _context.SaveChangesAsync();
                }
            }

            if (targetRoles.Contains("Instructor"))
            {
                var hasInstructor = await _context.Set<InstructorProfile>().AnyAsync(i => i.UserId == user.Id);
                if (!hasInstructor)
                {
                    _context.Set<InstructorProfile>().Add(new InstructorProfile
                    {
                        UserId = user.Id,
                        Bio = "EduHub Verified Instructor",
                        Expertise = "General",
                        YearsOfExperience = 1
                    });
                    await _context.SaveChangesAsync();
                }
            }

            _metadataStore.AddAuditLog(adminEmail, "Update Roles", user.Email ?? user.FullName, $"Roles: {string.Join(", ", targetRoles)}");
            return (true, $"Roles updated for {user.FullName}.");
        }

        public async Task<(bool success, string message)> ToggleUserLockAsync(string userId, string currentAdminId, string adminEmail)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return (false, "User not found.");
            if (user.Id == currentAdminId) return (false, "You cannot suspend your own account.");

            var isCurrentlyLocked = user.LockoutEnabled && user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;

            if (isCurrentlyLocked)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
                _metadataStore.AddAuditLog(adminEmail, "Activate User", user.Email ?? user.FullName, "Account unlocked");
                return (true, $"User '{user.FullName}' has been reactivated.");
            }
            else
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
                _metadataStore.AddAuditLog(adminEmail, "Suspend User", user.Email ?? user.FullName, "Account locked");
                return (true, $"User '{user.FullName}' has been suspended.");
            }
        }

        public async Task<(bool success, string message)> DeleteUserAsync(string userId, string currentAdminId, string adminEmail)
        {
            var user = await _userManager.Users
                .Include(u => u.StudentProfile)
                .Include(u => u.InstructorProfile)
                    .ThenInclude(ip => ip!.Courses)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return (false, "User not found.");
            if (user.Id == currentAdminId) return (false, "You cannot delete your own account.");

            if (user.InstructorProfile?.Courses != null && user.InstructorProfile.Courses.Any())
            {
                return (false, "Cannot delete an instructor who owns courses. Reassign or remove their courses first.");
            }

            if (user.StudentProfile != null)
            {
                var studentId = user.StudentProfile.Id;
                var enrollments = await _context.CourseEnrollments.Where(e => e.StudentId == studentId).ToListAsync();
                var enrollmentIds = enrollments.Select(e => e.Id).ToList();

                if (enrollmentIds.Any())
                {
                    var progress = await _context.LessonProgress.Where(lp => enrollmentIds.Contains(lp.EnrollmentId)).ToListAsync();
                    _context.LessonProgress.RemoveRange(progress);
                    _context.CourseEnrollments.RemoveRange(enrollments);
                }

                var favs = await _context.FavouriteCourses.Where(f => f.StudentId == studentId).ToListAsync();
                _context.FavouriteCourses.RemoveRange(favs);

                var notes = await _context.Notes.Where(n => n.StudentId == studentId).ToListAsync();
                _context.Notes.RemoveRange(notes);

                var reviews = await _context.Set<ReviewCourse>().Where(r => r.StudentId == studentId).ToListAsync();
                _context.Set<ReviewCourse>().RemoveRange(reviews);

                var certs = await _context.Certificate.Where(c => c.StudentId == studentId).ToListAsync();
                _context.Certificate.RemoveRange(certs);

                _context.StudentProfile.Remove(user.StudentProfile);
                await _context.SaveChangesAsync();
            }

            if (user.InstructorProfile != null)
            {
                var announcements = await _context.CourseAnnouncements.Where(a => a.InstructorId == user.InstructorProfile.Id).ToListAsync();
                _context.CourseAnnouncements.RemoveRange(announcements);
                _context.Set<InstructorProfile>().Remove(user.InstructorProfile);
                await _context.SaveChangesAsync();
            }

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return (false, string.Join(" ", result.Errors.Select(e => e.Description)));
            }

            _metadataStore.AddAuditLog(adminEmail, "Delete User", user.Email ?? user.FullName, "User deleted");
            return (true, $"User '{user.FullName}' has been deleted.");
        }

        // ==================== COURSE APPROVAL & QUALITY CONTROL ====================

        public async Task<AdminCoursesPageViewModel> GetCoursesAsync(string? search, string? statusFilter, int? categoryId)
        {
            statusFilter = string.IsNullOrWhiteSpace(statusFilter) ? "All" : statusFilter;
            var meta = _metadataStore.Load();
            var allCourses = await GetCoursesInternalAsync(meta);
            var categories = await _context.Category.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

            IEnumerable<AdminCourseItemViewModel> filtered = allCourses;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                filtered = filtered.Where(c =>
                    c.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.InstructorName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.CategoryName.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.Equals(statusFilter, "All", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(c => c.ApprovalStatus.Equals(statusFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                filtered = filtered.Where(c => c.CategoryId == categoryId.Value);
            }

            return new AdminCoursesPageViewModel
            {
                Search = search,
                StatusFilter = statusFilter,
                CategoryId = categoryId,
                TotalCount = allCourses.Count,
                ApprovedCount = allCourses.Count(c => c.ApprovalStatus == CourseApprovalStatuses.Approved),
                PendingCount = allCourses.Count(c => c.ApprovalStatus == CourseApprovalStatuses.Pending),
                ChangesRequestedCount = allCourses.Count(c => c.ApprovalStatus == CourseApprovalStatuses.ChangesRequested),
                RejectedCount = allCourses.Count(c => c.ApprovalStatus == CourseApprovalStatuses.Rejected),
                Categories = categories,
                AllTags = meta.Tags,
                Courses = filtered.OrderBy(c => c.ApprovalStatus == CourseApprovalStatuses.Pending ? 0 : 1)
                                  .ThenByDescending(c => c.EnrollmentsCount)
                                  .ToList()
            };
        }

        public async Task<AdminCoursePreviewViewModel?> GetCoursePreviewAsync(int courseId)
        {
            var meta = _metadataStore.Load();
            var course = await _context.Courses
                .AsNoTracking()
                .Include(c => c.Category)
                .Include(c => c.Instructor).ThenInclude(i => i.User)
                .Include(c => c.Sections).ThenInclude(s => s.Lessons)
                .Include(c => c.LearningOutcome)
                .Include(c => c.CourseEnrollments)
                .Include(c => c.CourseReviews)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null) return null;

            var approval = GetOrDefaultApproval(meta, course.Id, course.Status);
            var tagMap = meta.Tags.ToDictionary(t => t.Id, t => t);
            meta.CourseTags.TryGetValue(course.Id, out var tagIds);

            return new AdminCoursePreviewViewModel
            {
                Course = new AdminCourseItemViewModel
                {
                    Id = course.Id,
                    Title = course.Title,
                    Description = course.Description,
                    CategoryId = course.CategoryId,
                    CategoryName = course.Category?.Name ?? "Uncategorized",
                    InstructorName = course.Instructor?.User?.FullName ?? "Unknown",
                    InstructorEmail = course.Instructor?.User?.Email ?? "",
                    Level = course.Level,
                    Language = course.Language,
                    ImageUrl = course.ImageUrl,
                    BasePrice = course.BasePrice,
                    DiscountPrice = course.DiscountPrice,
                    IsFree = course.IsFree,
                    NumberOfHours = course.NumberOfHours,
                    SectionsCount = course.Sections?.Count ?? 0,
                    LessonsCount = course.Sections?.Sum(s => s.Lessons?.Count ?? 0) ?? 0,
                    EnrollmentsCount = course.CourseEnrollments?.Count ?? 0,
                    AverageRating = course.CourseReviews?.Any() == true ? Math.Round(course.CourseReviews.Average(r => r.Rating), 1) : 0,
                    ReviewsCount = course.CourseReviews?.Count ?? 0,
                    ApprovalStatus = approval.Status,
                    ReviewNotes = approval.ReviewNotes,
                    ReviewedBy = approval.ReviewedBy,
                    ReviewedAt = approval.ReviewedAt,
                    IsFeatured = approval.IsFeatured,
                    Tags = (tagIds ?? new List<int>()).Where(tagMap.ContainsKey).Select(id => tagMap[id]).ToList()
                },
                LearningOutcomes = course.LearningOutcome?.Select(o => o.Description).ToList() ?? new List<string>(),
                Sections = course.Sections?
                    .OrderBy(s => s.Order)
                    .Select(s => new AdminSectionPreviewViewModel
                    {
                        Title = s.Title,
                        Order = s.Order,
                        Lessons = s.Lessons?
                            .OrderBy(l => l.Order)
                            .Select(l => new AdminLessonPreviewViewModel
                            {
                                Title = l.Title,
                                DurationInSeconds = l.DurationInSeconds,
                                IsPreview = l.IsPreview
                            }).ToList() ?? new List<AdminLessonPreviewViewModel>()
                    }).ToList() ?? new List<AdminSectionPreviewViewModel>()
            };
        }

        public async Task<(bool success, string message)> UpdateCourseStatusAsync(int courseId, string status, string? reviewNotes, string adminEmail)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == courseId);
            if (course == null) return (false, "Course not found.");

            if (!CourseApprovalStatuses.All.Contains(status))
                return (false, "Invalid approval status.");

            _metadataStore.Update(data =>
            {
                if (!data.CourseApprovals.TryGetValue(courseId, out var record))
                {
                    record = new CourseApprovalRecord { CourseId = courseId };
                    data.CourseApprovals[courseId] = record;
                }
                record.Status = status;
                record.ReviewNotes = string.IsNullOrWhiteSpace(reviewNotes) ? null : reviewNotes.Trim();
                record.ReviewedBy = adminEmail;
                record.ReviewedAt = DateTime.UtcNow;
            });
            if (status == CourseApprovalStatuses.Approved)
            {
                course.Status = "Published";
            }
            else if (status == CourseApprovalStatuses.Pending)
            {
                course.Status = "Pending";
            }
            else if (status == CourseApprovalStatuses.Rejected || status == CourseApprovalStatuses.ChangesRequested)
            {
                course.Status = "Draft"; 
            }

            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
            _metadataStore.AddAuditLog(adminEmail, $"Course {status}", course.Title, reviewNotes);
            return (true, $"Course '{course.Title}' marked as {status}.");
        }

        public async Task<(bool success, string message)> ToggleFeaturedCourseAsync(int courseId, string adminEmail)
        {
            var course = await _context.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == courseId);
            if (course == null) return (false, "Course not found.");

            var isNowFeatured = _metadataStore.Update(data =>
            {
                if (!data.CourseApprovals.TryGetValue(courseId, out var record))
                {
                    record = new CourseApprovalRecord { CourseId = courseId, Status = CourseApprovalStatuses.Approved };
                    data.CourseApprovals[courseId] = record;
                }
                record.IsFeatured = !record.IsFeatured;
                return record.IsFeatured;
            });

            _metadataStore.AddAuditLog(adminEmail, isNowFeatured ? "Feature Course" : "Unfeature Course", course.Title);
            return (true, $"Course '{course.Title}' {(isNowFeatured ? "marked as featured" : "removed from featured")}.");
        }

        public async Task<(bool success, string message)> UpdateCourseTagsAsync(int courseId, List<int> tagIds, string adminEmail)
        {
            var course = await _context.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == courseId);
            if (course == null) return (false, "Course not found.");

            tagIds ??= new List<int>();
            _metadataStore.Update(data =>
            {
                var validIds = data.Tags.Select(t => t.Id).ToHashSet();
                data.CourseTags[courseId] = tagIds.Where(validIds.Contains).Distinct().ToList();
            });

            _metadataStore.AddAuditLog(adminEmail, "Update Course Tags", course.Title, $"Tags count: {tagIds.Count}");
            return (true, $"Tags updated for '{course.Title}'.");
        }

        public async Task<(bool success, string message)> DeleteCourseAsync(int courseId, string adminEmail)
        {
            var course = await _context.Courses
                .Include(c => c.Sections).ThenInclude(s => s.Lessons)
                .Include(c => c.LearningOutcome)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null) return (false, "Course not found.");

            var hasOrders = await _context.OrderItems.AnyAsync(oi => oi.CourseId == courseId);
            if (hasOrders)
            {
                return (false, "Cannot delete a course that has existing payment orders. Reject or suspend it instead.");
            }

            var lessonIds = course.Sections.SelectMany(s => s.Lessons).Select(l => l.Id).ToList();

            if (lessonIds.Any())
            {
                var lessonProgresses = await _context.LessonProgress.Where(lp => lessonIds.Contains(lp.LessonId)).ToListAsync();
                _context.LessonProgress.RemoveRange(lessonProgresses);

                var notes = await _context.Notes.Where(n => lessonIds.Contains(n.LessonId)).ToListAsync();
                _context.Notes.RemoveRange(notes);

                var announcements = await _context.CourseAnnouncements.Where(a => lessonIds.Contains(a.LessonId)).ToListAsync();
                _context.CourseAnnouncements.RemoveRange(announcements);
            }

            var enrollments = await _context.CourseEnrollments.Where(e => e.CourseId == courseId).ToListAsync();
            _context.CourseEnrollments.RemoveRange(enrollments);

            var favs = await _context.FavouriteCourses.Where(f => f.CourseId == courseId).ToListAsync();
            _context.FavouriteCourses.RemoveRange(favs);

            var reviews = await _context.Set<ReviewCourse>().Where(r => r.CourseId == courseId).ToListAsync();
            _context.Set<ReviewCourse>().RemoveRange(reviews);

            var certs = await _context.Certificate.Where(c => c.CourseId == courseId).ToListAsync();
            _context.Certificate.RemoveRange(certs);

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            _metadataStore.Update(data =>
            {
                data.CourseApprovals.Remove(courseId);
                data.CourseTags.Remove(courseId);
            });

            _metadataStore.AddAuditLog(adminEmail, "Delete Course", course.Title, $"Course #{courseId} deleted");
            return (true, $"Course '{course.Title}' deleted successfully.");
        }

        // ==================== CATEGORY & TAG MANAGEMENT ====================

        public async Task<AdminCategoriesPageViewModel> GetCategoriesAndTagsAsync()
        {
            var meta = _metadataStore.Load();
            var categories = await _context.Category
                .AsNoTracking()
                .Include(c => c.Courses)
                    .ThenInclude(co => co.CourseEnrollments)
                .ToListAsync();

            var revenueByCourse = await _context.OrderItems
                .AsNoTracking()
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.PaymentStatus == "Paid" || oi.Order.PaymentStatus == "Completed" || oi.Order.PaymentStatus == "paid")
                .GroupBy(oi => oi.CourseId)
                .Select(g => new { CourseId = g.Key, Revenue = g.Sum(x => x.Price) })
                .ToDictionaryAsync(x => x.CourseId, x => x.Revenue);

            var categoryItems = categories.Select(c => new AdminCategoryItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Icon = c.Icon,
                CoursesCount = c.Courses?.Count ?? 0,
                EnrollmentsCount = c.Courses?.Sum(co => co.CourseEnrollments?.Count ?? 0) ?? 0,
                Revenue = c.Courses?.Sum(co => revenueByCourse.TryGetValue(co.Id, out var rev) ? rev : 0) ?? 0
            }).OrderBy(c => c.Name).ToList();

            var tagItems = meta.Tags.Select(t => new AdminTagItemViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Slug = t.Slug,
                Color = t.Color,
                CoursesCount = meta.CourseTags.Count(kv => kv.Value.Contains(t.Id))
            }).OrderBy(t => t.Name).ToList();

            return new AdminCategoriesPageViewModel
            {
                Categories = categoryItems,
                Tags = tagItems
            };
        }

        public async Task<(bool success, string message)> CreateCategoryAsync(string name, string? icon, string adminEmail)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Category name is required.");

            var trimmed = name.Trim();
            var exists = await _context.Category.AnyAsync(c => c.Name.ToLower() == trimmed.ToLower());
            if (exists)
                return (false, $"Category '{trimmed}' already exists.");

            var category = new Category
            {
                Name = trimmed,
                Icon = string.IsNullOrWhiteSpace(icon) ? "bi bi-folder-fill" : icon.Trim()
            };

            _context.Category.Add(category);
            await _context.SaveChangesAsync();

            _metadataStore.AddAuditLog(adminEmail, "Create Category", trimmed);
            return (true, $"Category '{trimmed}' created.");
        }

        public async Task<(bool success, string message)> UpdateCategoryAsync(int id, string name, string? icon, string adminEmail)
        {
            var category = await _context.Category.FindAsync(id);
            if (category == null) return (false, "Category not found.");

            if (string.IsNullOrWhiteSpace(name))
                return (false, "Category name is required.");

            var trimmed = name.Trim();
            var duplicate = await _context.Category.AnyAsync(c => c.Id != id && c.Name.ToLower() == trimmed.ToLower());
            if (duplicate)
                return (false, $"Another category named '{trimmed}' already exists.");

            category.Name = trimmed;
            category.Icon = string.IsNullOrWhiteSpace(icon) ? category.Icon : icon.Trim();
            await _context.SaveChangesAsync();

            _metadataStore.AddAuditLog(adminEmail, "Update Category", trimmed);
            return (true, $"Category '{trimmed}' updated.");
        }

        public async Task<(bool success, string message)> DeleteCategoryAsync(int id, string adminEmail)
        {
            var category = await _context.Category
                .Include(c => c.Courses)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return (false, "Category not found.");
            if (category.Courses != null && category.Courses.Any())
                return (false, $"Cannot delete '{category.Name}' because {category.Courses.Count} course(s) are assigned to it.");

            _context.Category.Remove(category);
            await _context.SaveChangesAsync();

            _metadataStore.AddAuditLog(adminEmail, "Delete Category", category.Name);
            return (true, $"Category '{category.Name}' deleted.");
        }

        public (bool success, string message) CreateTag(string name, string? color, string adminEmail)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Tag name is required.");

            var trimmed = name.Trim();
            var slug = GenerateSlug(trimmed);

            var added = _metadataStore.Update(data =>
            {
                if (data.Tags.Any(t => t.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase)))
                    return false;

                var nextId = data.Tags.Any() ? data.Tags.Max(t => t.Id) + 1 : 1;
                data.Tags.Add(new AdminTag
                {
                    Id = nextId,
                    Name = trimmed,
                    Slug = slug,
                    Color = string.IsNullOrWhiteSpace(color) ? "#4F46E5" : color.Trim()
                });
                return true;
            });

            if (!added) return (false, $"Tag '{trimmed}' already exists.");

            _metadataStore.AddAuditLog(adminEmail, "Create Tag", trimmed);
            return (true, $"Tag '{trimmed}' created.");
        }

        public (bool success, string message) UpdateTag(int id, string name, string? color, string adminEmail)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Tag name is required.");

            var trimmed = name.Trim();
            var updated = _metadataStore.Update(data =>
            {
                var tag = data.Tags.FirstOrDefault(t => t.Id == id);
                if (tag == null) return "not_found";
                if (data.Tags.Any(t => t.Id != id && t.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase)))
                    return "duplicate";

                tag.Name = trimmed;
                tag.Slug = GenerateSlug(trimmed);
                if (!string.IsNullOrWhiteSpace(color))
                    tag.Color = color.Trim();
                return "ok";
            });

            if (updated == "not_found") return (false, "Tag not found.");
            if (updated == "duplicate") return (false, $"Tag '{trimmed}' already exists.");

            _metadataStore.AddAuditLog(adminEmail, "Update Tag", trimmed);
            return (true, $"Tag '{trimmed}' updated.");
        }

        public (bool success, string message) DeleteTag(int id, string adminEmail)
        {
            var removedName = _metadataStore.Update(data =>
            {
                var tag = data.Tags.FirstOrDefault(t => t.Id == id);
                if (tag == null) return null;
                data.Tags.Remove(tag);
                foreach (var key in data.CourseTags.Keys.ToList())
                {
                    data.CourseTags[key].RemoveAll(tid => tid == id);
                }
                return tag.Name;
            });

            if (removedName == null) return (false, "Tag not found.");

            _metadataStore.AddAuditLog(adminEmail, "Delete Tag", removedName);
            return (true, $"Tag '{removedName}' deleted.");
        }

        // ==================== SALES REPORTS & REVENUE ====================

        public async Task<AdminSalesReportViewModel> GetSalesReportAsync(DateTime? fromDate, DateTime? toDate, string? statusFilter, string? search)
        {
            var settings = _metadataStore.Load().Settings;

            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Course)
                        .ThenInclude(c => c.Category)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Course)
                        .ThenInclude(c => c.Instructor)
                            .ThenInclude(i => i.User)
                .AsQueryable();

            if (fromDate.HasValue)
                query = query.Where(o => o.OrderDate >= fromDate.Value.Date);

            if (toDate.HasValue)
            {
                var endOfDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(o => o.OrderDate <= endOfDay);
            }

            if (!string.IsNullOrWhiteSpace(statusFilter) && !statusFilter.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(o => o.PaymentStatus == statusFilter);
            }

            var orders = await query.OrderByDescending(o => o.OrderDate).ToListAsync();
            var users = await _userManager.Users.AsNoTracking().ToDictionaryAsync(u => u.Id, u => u);

            var orderSummaries = orders.Select(o =>
            {
                users.TryGetValue(o.StudentId, out var buyer);
                return new AdminOrderSummaryViewModel
                {
                    OrderId = o.Id,
                    StudentId = o.StudentId,
                    StudentName = buyer?.FullName ?? "Student User",
                    StudentEmail = buyer?.Email ?? o.StudentId,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    PaymentStatus = o.PaymentStatus,
                    StripeSessionId = o.StripeSessionId,
                    Items = o.OrderItems.Select(oi => new AdminOrderItemDetailViewModel
                    {
                        CourseId = oi.CourseId,
                        CourseTitle = oi.Course?.Title ?? $"Course #{oi.CourseId}",
                        Price = oi.Price
                    }).ToList()
                };
            }).ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                orderSummaries = orderSummaries.Where(o =>
                    o.StudentName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.StudentEmail.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.OrderId.ToString() == term ||
                    o.Items.Any(i => i.CourseTitle.Contains(term, StringComparison.OrdinalIgnoreCase))).ToList();
            }

            var paidOrders = orderSummaries.Where(o => IsPaidOrder(o.PaymentStatus)).ToList();
            var grossRevenue = paidOrders.Sum(o => o.TotalAmount);
            var commissionRate = settings.PlatformCommissionPercent / 100m;
            var platformCommission = Math.Round(grossRevenue * commissionRate, 2);
            var instructorPayouts = grossRevenue - platformCommission;

            var freeEnrollmentsCount = await _context.CourseEnrollments
                .AsNoTracking()
                .CountAsync(e => e.Course.IsFree);

            var paidCourseItems = orders
                .Where(o => IsPaidOrder(o.PaymentStatus))
                .SelectMany(o => o.OrderItems)
                .ToList();

            var categories = await _context.Category
                .AsNoTracking()
                .Include(c => c.Courses)
                    .ThenInclude(co => co.CourseEnrollments)
                .ToListAsync();

            var revenueByCategory = categories.Select(cat => new AdminCategoryRevenueViewModel
            {
                CategoryName = cat.Name,
                CoursesCount = cat.Courses?.Count ?? 0,
                EnrollmentsCount = cat.Courses?.Sum(co => co.CourseEnrollments?.Count ?? 0) ?? 0,
                Revenue = paidCourseItems
                    .Where(oi => oi.Course?.CategoryId == cat.Id)
                    .Sum(oi => oi.Price)
            }).OrderByDescending(c => c.Revenue).ToList();

            var instructorEarnings = await GetInstructorEarningsInternalAsync(settings.PlatformCommissionPercent);

            return new AdminSalesReportViewModel
            {
                FromDate = fromDate,
                ToDate = toDate,
                StatusFilter = statusFilter ?? "All",
                Search = search,
                GrossRevenue = grossRevenue,
                PlatformCommission = platformCommission,
                InstructorPayouts = instructorPayouts,
                CommissionPercent = settings.PlatformCommissionPercent,
                TotalOrders = orderSummaries.Count,
                PaidOrdersCount = paidOrders.Count,
                AverageOrderValue = paidOrders.Any() ? Math.Round(grossRevenue / paidOrders.Count, 2) : 0,
                TotalPaidCoursesSold = paidCourseItems.Count,
                TotalFreeEnrollments = freeEnrollmentsCount,
                Orders = orderSummaries,
                RevenueByCategory = revenueByCategory,
                InstructorEarnings = instructorEarnings
            };
        }

        public string GenerateSalesCsv(AdminSalesReportViewModel report)
        {
            var sb = new StringBuilder();
            sb.AppendLine("OrderId,OrderDate,StudentName,StudentEmail,Courses,TotalAmount,PaymentStatus,StripeSessionId");

            foreach (var o in report.Orders)
            {
                var courses = string.Join(" | ", o.Items.Select(i => i.CourseTitle.Replace("\"", "\"\"")));
                var studentName = o.StudentName.Replace("\"", "\"\"");
                var studentEmail = o.StudentEmail.Replace("\"", "\"\"");
                sb.AppendLine($"{o.OrderId},{o.OrderDate:yyyy-MM-dd HH:mm},\"{studentName}\",\"{studentEmail}\",\"{courses}\",{o.TotalAmount.ToString("F2", CultureInfo.InvariantCulture)},{o.PaymentStatus},{o.StripeSessionId}");
            }

            return sb.ToString();
        }

        // ==================== CHART.JS ANALYTICS ====================

        public async Task<AdminAnalyticsViewModel> GetAnalyticsAsync()
        {
            var settings = _metadataStore.Load().Settings;

            var courses = await _context.Courses
                .AsNoTracking()
                .Include(c => c.Category)
                .Include(c => c.Instructor).ThenInclude(i => i.User)
                .Include(c => c.CourseEnrollments)
                .Include(c => c.CourseReviews)
                .ToListAsync();

            var paidOrders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .Where(o => o.PaymentStatus == "Paid" || o.PaymentStatus == "Completed" || o.PaymentStatus == "paid")
                .ToListAsync();

            var orderItemsByCourse = paidOrders
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => oi.CourseId)
                .ToDictionary(g => g.Key, g => new
                {
                    SalesCount = g.Count(),
                    Revenue = g.Sum(x => x.Price)
                });

            var coursePerformances = courses.Select(c =>
            {
                orderItemsByCourse.TryGetValue(c.Id, out var sales);
                var enrollments = c.CourseEnrollments?.ToList() ?? new List<CourseEnrollment>();
                return new AdminCoursePerformanceViewModel
                {
                    CourseId = c.Id,
                    Title = c.Title,
                    InstructorName = c.Instructor?.User?.FullName ?? "Unknown",
                    CategoryName = c.Category?.Name ?? "General",
                    EnrollmentsCount = enrollments.Count,
                    SalesCount = sales?.SalesCount ?? 0,
                    Revenue = sales?.Revenue ?? 0m,
                    AverageCompletion = enrollments.Any()
                        ? Math.Round(enrollments.Average(e => e.ProgressPercentage), 1)
                        : 0,
                    AverageRating = c.CourseReviews?.Any() == true
                        ? Math.Round(c.CourseReviews.Average(r => r.Rating), 2)
                        : 0
                };
            }).ToList();

            // 1. Best-selling courses (top 7 by sales/enrollments/revenue)
            var bestSelling = coursePerformances
                .OrderByDescending(c => c.Revenue)
                .ThenByDescending(c => c.EnrollmentsCount)
                .Take(7)
                .ToList();

            // 2. Course completion rates
            var allEnrollments = await _context.CourseEnrollments.AsNoTracking().ToListAsync();
            var completionTop = coursePerformances
                .OrderByDescending(c => c.EnrollmentsCount)
                .Take(7)
                .ToList();

            // 3. Instructor earnings
            var instructorEarnings = await GetInstructorEarningsInternalAsync(settings.PlatformCommissionPercent);
            var topInstructors = instructorEarnings.Take(7).ToList();

            // 4. Student engagement metrics
            var completedLessonsCount = await _context.LessonProgress.AsNoTracking().CountAsync(lp => lp.IsCompleted);
            var activeLessonProgressCount = await _context.LessonProgress.AsNoTracking().CountAsync();
            var notesCount = await _context.Notes.AsNoTracking().CountAsync();
            var reviewsCount = await _context.Set<ReviewCourse>().AsNoTracking().CountAsync();
            var certificatesCount = await _context.Certificate.AsNoTracking().CountAsync();
            var wishlistSavesCount = await _context.FavouriteCourses.AsNoTracking().CountAsync();

            // 5. Revenue trends over time (last 6 months + any earlier order months)
            var now = DateTime.UtcNow;
            var monthBuckets = Enumerable.Range(0, 6)
                .Select(i => new DateTime(now.Year, now.Month, 1).AddMonths(-5 + i))
                .ToList();

            if (paidOrders.Any())
            {
                var earliestOrderMonth = paidOrders.Min(o => new DateTime(o.OrderDate.Year, o.OrderDate.Month, 1));
                if (earliestOrderMonth < monthBuckets.First() && (monthBuckets.First().Year - earliestOrderMonth.Year) * 12 + (monthBuckets.First().Month - earliestOrderMonth.Month) <= 12)
                {
                    var expanded = new List<DateTime>();
                    var cursor = earliestOrderMonth;
                    var end = monthBuckets.Last();
                    while (cursor <= end)
                    {
                        expanded.Add(cursor);
                        cursor = cursor.AddMonths(1);
                    }
                    monthBuckets = expanded;
                }
            }

            var ordersByMonth = paidOrders
                .GroupBy(o => new DateTime(o.OrderDate.Year, o.OrderDate.Month, 1))
                .ToDictionary(g => g.Key, g => new { Revenue = g.Sum(x => x.TotalAmount), Count = g.Count() });

            var trendLabels = new List<string>();
            var trendValues = new List<decimal>();
            var trendCounts = new List<int>();

            foreach (var month in monthBuckets)
            {
                trendLabels.Add(month.ToString("MMM yyyy", CultureInfo.InvariantCulture));
                if (ordersByMonth.TryGetValue(month, out var bucket))
                {
                    trendValues.Add(bucket.Revenue);
                    trendCounts.Add(bucket.Count);
                }
                else
                {
                    trendValues.Add(0m);
                    trendCounts.Add(0);
                }
            }

            return new AdminAnalyticsViewModel
            {
                BestSellingCourseLabels = bestSelling.Select(c => TruncateLabel(c.Title, 26)).ToList(),
                BestSellingCourseEnrollments = bestSelling.Select(c => c.EnrollmentsCount).ToList(),
                BestSellingCourseRevenues = bestSelling.Select(c => c.Revenue).ToList(),

                CompletionCourseLabels = completionTop.Select(c => TruncateLabel(c.Title, 24)).ToList(),
                CompletionCourseRates = completionTop.Select(c => c.AverageCompletion).ToList(),
                CompletedEnrollmentsCount = allEnrollments.Count(e => e.ProgressPercentage >= 100 || e.CompletionDate != null),
                InProgressEnrollmentsCount = allEnrollments.Count(e => e.ProgressPercentage > 0 && e.ProgressPercentage < 100 && e.CompletionDate == null),
                NotStartedEnrollmentsCount = allEnrollments.Count(e => e.ProgressPercentage <= 0 && e.CompletionDate == null),

                InstructorLabels = topInstructors.Select(i => i.InstructorName).ToList(),
                InstructorGrossRevenues = topInstructors.Select(i => i.GrossRevenue).ToList(),
                InstructorNetEarnings = topInstructors.Select(i => i.NetEarnings).ToList(),

                TotalEnrollmentsCount = allEnrollments.Count,
                CompletedLessonsCount = completedLessonsCount,
                ActiveLessonProgressCount = activeLessonProgressCount,
                NotesCount = notesCount,
                ReviewsCount = reviewsCount,
                CertificatesCount = certificatesCount,
                WishlistSavesCount = wishlistSavesCount,

                RevenueTrendLabels = trendLabels,
                RevenueTrendValues = trendValues,
                RevenueTrendOrderCounts = trendCounts,

                TopCourses = bestSelling,
                TopInstructors = instructorEarnings
            };
        }

        // ==================== CERTIFICATES ====================

        public async Task<AdminCertificatesPageViewModel> GetCertificatesAsync(string? search)
        {
            var certs = await _context.Certificate
                .AsNoTracking()
                .Include(c => c.Student).ThenInclude(s => s.User)
                .OrderByDescending(c => c.IssuedAt)
                .ToListAsync();

            var items = certs.Select(c => new AdminCertificateItemViewModel
            {
                Id = c.Id,
                StudentName = c.Student?.User?.FullName ?? $"Student #{c.StudentId}",
                StudentEmail = c.Student?.User?.Email ?? "",
                CourseName = c.CourseName,
                InstructorName = c.InstructorName,
                CertificateUrl = c.CertificateUrl,
                IssuedAt = c.IssuedAt
            }).ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                items = items.Where(c =>
                    c.StudentName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.CourseName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.InstructorName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.CredentialId.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            return new AdminCertificatesPageViewModel
            {
                Search = search,
                TotalCertificates = items.Count,
                UniqueStudents = items.Select(i => i.StudentEmail).Distinct().Count(),
                UniqueCourses = items.Select(i => i.CourseName).Distinct().Count(),
                Certificates = items
            };
        }

        public async Task<(bool success, string message)> DeleteCertificateAsync(int id, string adminEmail)
        {
            var cert = await _context.Certificate.FindAsync(id);
            if (cert == null) return (false, "Certificate not found.");

            _context.Certificate.Remove(cert);
            await _context.SaveChangesAsync();

            _metadataStore.AddAuditLog(adminEmail, "Revoke Certificate", $"{cert.CourseName} (#{cert.Id})");
            return (true, "Certificate revoked.");
        }

        // ==================== SETTINGS & SYSTEM HEALTH ====================

        public async Task<AdminSettingsViewModel> GetSettingsViewModelAsync()
        {
            var meta = _metadataStore.Load();
            bool dbOk = false;
            try
            {
                dbOk = await _context.Database.CanConnectAsync();
            }
            catch
            {
                dbOk = false;
            }

            var stripeConfigured = !string.IsNullOrWhiteSpace(_configuration["Stripe:SecretKey"]);
            var certifierConfigured = !string.IsNullOrWhiteSpace(_configuration["Certifier:BaseUrl"]);

            return new AdminSettingsViewModel
            {
                Settings = meta.Settings,
                AuditLogs = meta.AuditLogs.Take(30).ToList(),
                DatabaseConnected = dbOk,
                StripeConfigured = stripeConfigured,
                CertifierConfigured = certifierConfigured,
                EnvironmentName = _environment.EnvironmentName,
                TotalDatabaseTablesChecked = dbOk ? await _context.Courses.CountAsync() : 0
            };
        }

        public (bool success, string message) SaveSettings(PlatformSettings settings, string adminEmail)
        {
            settings.PlatformCommissionPercent = Math.Clamp(settings.PlatformCommissionPercent, 0m, 100m);
            settings.TaxRatePercent = Math.Clamp(settings.TaxRatePercent, 0m, 100m);
            settings.MaxVideoUploadSizeMb = Math.Clamp(settings.MaxVideoUploadSizeMb, 10, 5120);

            _metadataStore.Update(data =>
            {
                data.Settings = settings;
            });

            _metadataStore.AddAuditLog(adminEmail, "Update Platform Settings", settings.PlatformName,
                $"Commission: {settings.PlatformCommissionPercent}%, Maintenance: {settings.MaintenanceMode}");

            return (true, "Platform settings saved successfully.");
        }

        // ==================== PRIVATE HELPERS ====================

        private async Task<List<AdminCourseItemViewModel>> GetCoursesInternalAsync(AdminMetadataData meta)
        {
            var courses = await _context.Courses
                .AsNoTracking()
                .Include(c => c.Category)
                .Include(c => c.Instructor).ThenInclude(i => i.User)
                .Include(c => c.Sections).ThenInclude(s => s.Lessons)
                .Include(c => c.CourseEnrollments)
                .Include(c => c.CourseReviews)
                .ToListAsync();

            var revenueByCourse = await _context.OrderItems
                .AsNoTracking()
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.PaymentStatus == "Paid" || oi.Order.PaymentStatus == "Completed" || oi.Order.PaymentStatus == "paid")
                .GroupBy(oi => oi.CourseId)
                .Select(g => new { CourseId = g.Key, Revenue = g.Sum(x => x.Price) })
                .ToDictionaryAsync(x => x.CourseId, x => x.Revenue);

            var tagMap = meta.Tags.ToDictionary(t => t.Id, t => t);

            return courses.Select(c =>
            {
                var approval = GetOrDefaultApproval(meta, c.Id, c.Status);
                meta.CourseTags.TryGetValue(c.Id, out var tagIds);
                revenueByCourse.TryGetValue(c.Id, out var rev);
                var enrollments = c.CourseEnrollments?.ToList() ?? new List<CourseEnrollment>();

                return new AdminCourseItemViewModel
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    CategoryId = c.CategoryId,
                    CategoryName = c.Category?.Name ?? "Uncategorized",
                    InstructorName = c.Instructor?.User?.FullName ?? "Unknown",
                    InstructorEmail = c.Instructor?.User?.Email ?? "",
                    Level = c.Level,
                    Language = c.Language,
                    ImageUrl = c.ImageUrl,
                    BasePrice = c.BasePrice,
                    DiscountPrice = c.DiscountPrice,
                    IsFree = c.IsFree,
                    NumberOfHours = c.NumberOfHours,
                    SectionsCount = c.Sections?.Count ?? 0,
                    LessonsCount = c.Sections?.Sum(s => s.Lessons?.Count ?? 0) ?? 0,
                    EnrollmentsCount = enrollments.Count,
                    AverageRating = c.CourseReviews?.Any() == true
                        ? Math.Round(c.CourseReviews.Average(r => r.Rating), 1)
                        : 0,
                    ReviewsCount = c.CourseReviews?.Count ?? 0,
                    TotalRevenue = rev,
                    AverageCompletion = enrollments.Any()
                        ? Math.Round(enrollments.Average(e => e.ProgressPercentage), 1)
                        : 0,
                    ApprovalStatus = approval.Status,
                    ReviewNotes = approval.ReviewNotes,
                    ReviewedBy = approval.ReviewedBy,
                    ReviewedAt = approval.ReviewedAt,
                    IsFeatured = approval.IsFeatured,
                    Tags = (tagIds ?? new List<int>()).Where(tagMap.ContainsKey).Select(id => tagMap[id]).ToList()
                };
            }).ToList();
        }

        private async Task<List<AdminInstructorEarningViewModel>> GetInstructorEarningsInternalAsync(decimal commissionPercent)
        {
            var instructors = await _context.Set<InstructorProfile>()
                .AsNoTracking()
                .Include(i => i.User)
                .Include(i => i.Courses)
                    .ThenInclude(c => c.CourseEnrollments)
                .ToListAsync();

            var revenueByCourse = await _context.OrderItems
                .AsNoTracking()
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.PaymentStatus == "Paid" || oi.Order.PaymentStatus == "Completed" || oi.Order.PaymentStatus == "paid")
                .GroupBy(oi => oi.CourseId)
                .Select(g => new { CourseId = g.Key, Revenue = g.Sum(x => x.Price) })
                .ToDictionaryAsync(x => x.CourseId, x => x.Revenue);

            var feeRatio = commissionPercent / 100m;

            return instructors.Select(i =>
            {
                var gross = i.Courses?.Sum(c => revenueByCourse.TryGetValue(c.Id, out var r) ? r : 0m) ?? 0m;
                var fee = Math.Round(gross * feeRatio, 2);
                var net = gross - fee;

                return new AdminInstructorEarningViewModel
                {
                    InstructorId = i.Id,
                    InstructorName = i.User?.FullName ?? $"Instructor #{i.Id}",
                    InstructorEmail = i.User?.Email ?? "",
                    Expertise = i.Expertise,
                    CoursesCount = i.Courses?.Count ?? 0,
                    StudentsCount = i.Courses?.Sum(c => c.CourseEnrollments?.Count ?? 0) ?? 0,
                    GrossRevenue = gross,
                    PlatformFee = fee,
                    NetEarnings = net
                };
            })
            .OrderByDescending(i => i.GrossRevenue)
            .ThenByDescending(i => i.StudentsCount)
            .ToList();
        }

        private static CourseApprovalRecord GetOrDefaultApproval(AdminMetadataData meta,int courseId, string dbStatus)
        {
            meta.CourseApprovals.TryGetValue(courseId, out var rec);

            // Instructor submitted the course
            if (string.Equals(dbStatus, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                return new CourseApprovalRecord
                {
                    CourseId = courseId,
                    Status = CourseApprovalStatuses.Pending,
                    IsFeatured = rec?.IsFeatured ?? false
                };
            }

            // Admin approved the course
            if (string.Equals(dbStatus, "Published", StringComparison.OrdinalIgnoreCase))
            {
                if (rec != null)
                {
                    rec.Status = CourseApprovalStatuses.Approved;
                    return rec;
                }

                return new CourseApprovalRecord
                {
                    CourseId = courseId,
                    Status = CourseApprovalStatuses.Approved
                };
            }

            // Keep previous admin decision if available
            if (rec != null)
                return rec;

            return new CourseApprovalRecord
            {
                CourseId = courseId,
                Status = CourseApprovalStatuses.Rejected
            };
        }

        private static bool IsPaidOrder(string? status)
        {
            if (string.IsNullOrWhiteSpace(status)) return false;
            return status.Equals("Paid", StringComparison.OrdinalIgnoreCase) ||
                   status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
                   status.Equals("Succeeded", StringComparison.OrdinalIgnoreCase);
        }

        private static string GenerateSlug(string input)
        {
            var lower = input.ToLowerInvariant().Trim();
            var sb = new StringBuilder();
            bool lastDash = false;
            foreach (var ch in lower)
            {
                if (char.IsLetterOrDigit(ch))
                {
                    sb.Append(ch);
                    lastDash = false;
                }
                else if (!lastDash && sb.Length > 0)
                {
                    sb.Append('-');
                    lastDash = true;
                }
            }
            return sb.ToString().Trim('-');
        }

        private static string TruncateLabel(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength) return text;
            return text[..(maxLength - 1)] + "…";
        }
    }
}
