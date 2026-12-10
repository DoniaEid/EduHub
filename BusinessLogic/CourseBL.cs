
using EduHub.Models;
using EduHub.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EduHub.BusinessLogic
{
    public class CourseBL
    {
        private readonly EduHub.ApplicationDBContext.EduHubDbContext _context;

        public CourseBL(EduHub.ApplicationDBContext.EduHubDbContext context)
        {
            _context = context;
        }

        // ================= ADD REVIEW =================

        public async Task<bool> AddReviewAsync(
            int courseId,
            string userId,
            int rating,
            string comment)
        {
            var studentProfile = await _context.Set<StudentProfile>()
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (studentProfile == null)
                return false;

            var hasEnrolled = await _context.Set<CourseEnrollment>()
                .AnyAsync(e => e.CourseId == courseId &&
                               e.StudentId == studentProfile.Id);

            if (!hasEnrolled)
                return false;

            var review = new ReviewCourse
            {
                CourseId = courseId,
                StudentId = studentProfile.Id,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now
            };

            _context.Set<ReviewCourse>().Add(review);

            await _context.SaveChangesAsync();

            return true;
        }


        // ================= GET COURSE DETAILS =================

        public async Task<Course?> GetCourseDetailsAsync(int id)
        {
            return await _context.Courses
                .Include(c => c.Instructor)
                    .ThenInclude(i => i.User)
                .Include(c => c.Sections)
                    .ThenInclude(s => s.Lessons)
                .Include(c => c.LearningOutcome)
                .Include(c => c.CourseReviews)
                    .ThenInclude(r => r.Student)
                        .ThenInclude(s => s.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }


        // ================= CHECK ENROLLMENT =================

        public async Task<bool> IsStudentEnrolledAsync(int courseId, string userId)
        {
            var student = await _context.Set<StudentProfile>()
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null)
                return false;

            return await _context.Set<CourseEnrollment>()
                .AnyAsync(e => e.CourseId == courseId &&
                               e.StudentId == student.Id);
        }


        // ================= CONTAIN COURSE =================

        public async Task<CoursePlayerViewModel> ContainCourse(
            int id,
            ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException();

            CoursePlayerViewModel coursePlayerViewModel =
                new CoursePlayerViewModel();

            coursePlayerViewModel.EnrollmentId =
                await GetEnrollmentIdAsync(id, user);

            coursePlayerViewModel.Sections = await _context.Section
                .Where(x => x.CourseId == id)

                .Include(x => x.Lessons)
                    .ThenInclude(x => x.LessonProgresses
                        .Where(lp => lp.EnrollmentId ==
                                     coursePlayerViewModel.EnrollmentId))

                .Include(x => x.Lessons)
                    .ThenInclude(x => x.Notes
                        .Where(n => n.Student.UserId == userId))

                .ToListAsync();

            coursePlayerViewModel.PercentageCompleted =
                await _context.CourseEnrollments
                    .Where(e => e.Id ==
                                coursePlayerViewModel.EnrollmentId)
                    .Select(e => e.ProgressPercentage)
                    .FirstOrDefaultAsync();

            return coursePlayerViewModel;
        }


        // ================= GET ENROLLMENT ID =================

        public async Task<int> GetEnrollmentIdAsync(
            int id,
            ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException();

            var studentId = await _context.StudentProfiles
                .Where(s => s.UserId == userId)
                .Select(s => s.Id)
                .FirstOrDefaultAsync();

            if (studentId == 0)
                throw new UnauthorizedAccessException();

            return await _context.CourseEnrollments
                .Where(x => x.CourseId == id &&
                            x.StudentId == studentId)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();
        }


        // ================= UPDATE LESSON PROGRESS =================

        public async Task<int> UpdateLessonProgressAsync(
            UpdateLessonProgressViewModel model,
            ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException();

            var studentId = await _context.StudentProfiles
                .Where(s => s.UserId == userId)
                .Select(s => s.Id)
                .FirstOrDefaultAsync();

            if (studentId == 0)
                throw new UnauthorizedAccessException();

            // Check enrollment belongs to the logged-in student
            var enroll = await _context.CourseEnrollments
                .FirstOrDefaultAsync(e =>
                    e.Id == model.EnrollmentId &&
                    e.CourseId == model.CourseId &&
                    e.StudentId == studentId);

            if (enroll == null)
                throw new UnauthorizedAccessException();

            // Get all lessons belonging to this course
            var lessonIds = await _context.Section
                .Where(s => s.CourseId == model.CourseId)
                .SelectMany(s => s.Lessons)
                .Select(l => l.Id)
                .ToListAsync();

            if (!lessonIds.Contains(model.LessonId))
                throw new UnauthorizedAccessException();

            var incomingPercentage =
                Math.Clamp(model.ProgressPercentage, 0, 100);

            var incomingWatchedSeconds =
                Math.Max(0, model.WatchedSeconds);

            var lesson = await _context.LessonProgress
                .FirstOrDefaultAsync(x =>
                    x.LessonId == model.LessonId &&
                    x.EnrollmentId == model.EnrollmentId);

            if (lesson != null)
            {
                if (!lesson.IsCompleted)
                {
                    lesson.WatchedSeconds = incomingWatchedSeconds;
                    lesson.ProgressPercentage = incomingPercentage;
                    lesson.IsCompleted = incomingPercentage >= 100;
                }

                lesson.LastWatchedAt = DateTime.Now;
            }
            else
            {
                lesson = new LessonProgress
                {
                    LessonId = model.LessonId,
                    EnrollmentId = model.EnrollmentId,
                    ProgressPercentage = incomingPercentage,
                    LastWatchedAt = DateTime.Now,
                    WatchedSeconds = incomingWatchedSeconds,
                    IsCompleted = incomingPercentage >= 100
                };

                _context.LessonProgress.Add(lesson);
            }

            await _context.SaveChangesAsync();

            var progressByLesson = await _context.LessonProgress
                .Where(lp =>
                    lp.EnrollmentId == model.EnrollmentId &&
                    lessonIds.Contains(lp.LessonId))
                .GroupBy(lp => lp.LessonId)
                .Select(g => new
                {
                    LessonId = g.Key,
                    Progress = g.Max(lp => lp.ProgressPercentage)
                })
                .ToDictionaryAsync(
                    x => x.LessonId,
                    x => x.Progress
                );

            double totalProgress = 0;

            foreach (var lessonId in lessonIds)
            {
                if (progressByLesson.TryGetValue(
                    lessonId, out var progress))
                {
                    totalProgress += Math.Clamp(progress, 0, 100);
                }
            }

            enroll.ProgressPercentage = lessonIds.Count == 0
                ? 0
                : Math.Clamp(
                    totalProgress / lessonIds.Count,
                    0,
                    100
                );

            await _context.SaveChangesAsync();

            return lesson.Id;
        }


        // ================= GET COURSE PROGRESS =================

        public async Task<double> GetCourseProgressAsync(int enrollmentId)
        {
            var progress = await _context.CourseEnrollments
                .Where(e => e.Id == enrollmentId)
                .Select(e => e.ProgressPercentage)
                .FirstOrDefaultAsync();

            return progress;
        }


        // =====================================================
        //                       NOTES
        // =====================================================


        // ================= ADD NOTE =================

        public async Task<Notes?> AddNote(
            int lessonId,
            string noteContent,
            ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException();

            var studentId = await _context.StudentProfiles
                .Where(s => s.UserId == userId)
                .Select(s => s.Id)
                .FirstOrDefaultAsync();

            if (studentId == 0)
                throw new UnauthorizedAccessException();

            var lessonExists = await _context.Lesson
                .AnyAsync(l => l.Id == lessonId);

            if (!lessonExists)
                return null;

            var newNote = new Notes
            {
                LessonId = lessonId,
                StudentId = studentId,
                NoteContent = noteContent,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notes.Add(newNote);

            await _context.SaveChangesAsync();

            return newNote;
        }



        public async Task<bool> EditNote(
            int noteId,
            string newText,
            ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException();

            var studentId = await _context.StudentProfiles
                .Where(s => s.UserId == userId)
                .Select(s => s.Id)
                .FirstOrDefaultAsync();

            if (studentId == 0)
                throw new UnauthorizedAccessException();

            // Only the owner can edit the note
            var note = await _context.Notes
                .FirstOrDefaultAsync(n =>
                    n.Id == noteId &&
                    n.StudentId == studentId);

            if (note == null)
                return false;

            note.NoteContent = newText;
            note.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<bool> DeleteNote(
            int noteId,
            ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException();

            var studentId = await _context.StudentProfiles
                .Where(s => s.UserId == userId)
                .Select(s => s.Id)
                .FirstOrDefaultAsync();

            if (studentId == 0)
                throw new UnauthorizedAccessException();

            var note = await _context.Notes
                .FirstOrDefaultAsync(n =>
                    n.Id == noteId &&
                    n.StudentId == studentId);

            if (note == null)
                return false;

            _context.Notes.Remove(note);

            await _context.SaveChangesAsync();

            return true;
        }


        public object GetAnnouncements(int lessonId)
        {
            return _context.CourseAnnouncements
                .AsNoTracking()
                .Where(a => a.LessonId== lessonId)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new
                {
                    a.Title,
                    a.Description,
                    a.CreatedAt,
                    a.FileUrl
                })
                .ToList();
        }

    }
}
