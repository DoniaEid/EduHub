using System.Text.Json;

namespace EduHub.Services
{
    public static class CourseApprovalStatuses
    {
        public const string Approved = "Approved";
        public const string Pending = "Pending";
        public const string Rejected = "Rejected";
        public const string ChangesRequested = "ChangesRequested";

        public static readonly string[] All = { Pending, Approved, ChangesRequested, Rejected };
    }

    public class CourseApprovalRecord
    {
        public int CourseId { get; set; }
        public string Status { get; set; } = CourseApprovalStatuses.Approved;
        public string? ReviewNotes { get; set; }
        public string? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public bool IsFeatured { get; set; }
    }

    public class AdminTag
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Color { get; set; } = "#4F46E5";
    }

    public class PlatformSettings
    {
        public string PlatformName { get; set; } = "EduHub";
        public string PlatformTagline { get; set; } = "Unlock Your Potential Through Learning";
        public string SupportEmail { get; set; } = "support@eduhub.com";
        public string Currency { get; set; } = "USD";
        public decimal PlatformCommissionPercent { get; set; } = 20m;
        public decimal TaxRatePercent { get; set; } = 0m;
        public bool AllowPublicRegistration { get; set; } = true;
        public bool RequireCourseApproval { get; set; } = true;
        public bool MaintenanceMode { get; set; } = false;
        public bool EnableCertificates { get; set; } = true;
        public string CertificateIssuerName { get; set; } = "EduHub Academy";
        public int MaxVideoUploadSizeMb { get; set; } = 500;
        public string StripeMode { get; set; } = "Test";
        public bool EnableReviewsModeration { get; set; } = false;
    }

    public class AdminAuditLog
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string AdminEmail { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Target { get; set; } = string.Empty;
        public string? Details { get; set; }
    }

    public class AdminMetadataData
    {
        public Dictionary<int, CourseApprovalRecord> CourseApprovals { get; set; } = new();
        public List<AdminTag> Tags { get; set; } = new();
        public Dictionary<int, List<int>> CourseTags { get; set; } = new();
        public PlatformSettings Settings { get; set; } = new();
        public List<AdminAuditLog> AuditLogs { get; set; } = new();
    }

    /// <summary>
    /// Thread-safe JSON store in App_Data for admin-specific metadata (course approval workflow,
    /// tags, platform settings, and audit logs) so existing EF Core schema and migrations remain untouched.
    /// </summary>
    public class AdminMetadataStore
    {
        private static readonly object FileLock = new();
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        private readonly string _filePath;

        public AdminMetadataStore(IWebHostEnvironment environment)
        {
            var appDataDir = Path.Combine(environment.ContentRootPath, "App_Data");
            Directory.CreateDirectory(appDataDir);
            _filePath = Path.Combine(appDataDir, "admin-metadata.json");
        }

        public AdminMetadataData Load()
        {
            lock (FileLock)
            {
                if (!File.Exists(_filePath))
                {
                    var seeded = CreateDefaultData();
                    SaveInternal(seeded);
                    return seeded;
                }

                try
                {
                    var json = File.ReadAllText(_filePath);
                    var data = JsonSerializer.Deserialize<AdminMetadataData>(json, JsonOptions);
                    if (data == null)
                    {
                        data = CreateDefaultData();
                        SaveInternal(data);
                    }
                    data.CourseApprovals ??= new();
                    data.Tags ??= new();
                    data.CourseTags ??= new();
                    data.Settings ??= new();
                    data.AuditLogs ??= new();
                    return data;
                }
                catch
                {
                    var fallback = CreateDefaultData();
                    SaveInternal(fallback);
                    return fallback;
                }
            }
        }

        public void Save(AdminMetadataData data)
        {
            lock (FileLock)
            {
                SaveInternal(data);
            }
        }

        public TResult Update<TResult>(Func<AdminMetadataData, TResult> mutator)
        {
            lock (FileLock)
            {
                var data = LoadUnlocked();
                var result = mutator(data);
                SaveInternal(data);
                return result;
            }
        }

        public void Update(Action<AdminMetadataData> mutator)
        {
            lock (FileLock)
            {
                var data = LoadUnlocked();
                mutator(data);
                SaveInternal(data);
            }
        }

        public void AddAuditLog(string adminEmail, string action, string target, string? details = null)
        {
            Update(data =>
            {
                var nextId = data.AuditLogs.Any() ? data.AuditLogs.Max(a => a.Id) + 1 : 1;
                data.AuditLogs.Insert(0, new AdminAuditLog
                {
                    Id = nextId,
                    Timestamp = DateTime.UtcNow,
                    AdminEmail = adminEmail,
                    Action = action,
                    Target = target,
                    Details = details
                });

                if (data.AuditLogs.Count > 250)
                {
                    data.AuditLogs = data.AuditLogs.Take(250).ToList();
                }
            });
        }

        private AdminMetadataData LoadUnlocked()
        {
            if (!File.Exists(_filePath))
            {
                var seeded = CreateDefaultData();
                SaveInternal(seeded);
                return seeded;
            }

            try
            {
                var json = File.ReadAllText(_filePath);
                var data = JsonSerializer.Deserialize<AdminMetadataData>(json, JsonOptions) ?? CreateDefaultData();
                data.CourseApprovals ??= new();
                data.Tags ??= new();
                data.CourseTags ??= new();
                data.Settings ??= new();
                data.AuditLogs ??= new();
                return data;
            }
            catch
            {
                return CreateDefaultData();
            }
        }

        private void SaveInternal(AdminMetadataData data)
        {
            var json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(_filePath, json);
        }

        private static AdminMetadataData CreateDefaultData()
        {
            return new AdminMetadataData
            {
                Tags = new List<AdminTag>
                {
                    new() { Id = 1, Name = "Bestseller", Slug = "bestseller", Color = "#2563EB" },
                    new() { Id = 2, Name = "Career Track", Slug = "career-track", Color = "#7C3AED" },
                    new() { Id = 3, Name = "Hands-On", Slug = "hands-on", Color = "#059669" },
                    new() { Id = 4, Name = "Beginner Friendly", Slug = "beginner-friendly", Color = "#0891B2" },
                    new() { Id = 5, Name = "AI & Data", Slug = "ai-data", Color = "#DB2777" },
                    new() { Id = 6, Name = "Certificate Included", Slug = "certificate-included", Color = "#D97706" }
                },
                Settings = new PlatformSettings()
            };
        }
    }
}
