namespace EduHub.BusinessLogic
{
    public class InstructorBL
    {
        private readonly EduHubDbContext _context;

        public InstructorBL(EduHubDbContext context)
        {
            _context = context;
        }

        public async Task<InstructorDashboardViewModel> GetDashboardStatsAsync(string userId)
        {
            var model = new InstructorDashboardViewModel();

            var instructor = await _context.Set<InstructorProfile>()
                                           .FirstOrDefaultAsync(i => i.UserId == userId);
            if (instructor == null) return model;

            var courses = await _context.Courses
                                        .Where(c => c.InstructorId == instructor.Id)
                                        .ToListAsync();

            model.MyCourses = courses;
            model.ActiveCourses = courses.Count;

            var courseIds = courses.Select(c => c.Id).ToList();

            model.TotalStudents = await _context.Set<CourseEnrollment>()
                                                .CountAsync(e => courseIds.Contains(e.CourseId));

            model.TotalRevenue = await _context.Set<OrderItem>()
                                               .Where(oi => courseIds.Contains(oi.CourseId))
                                               .SumAsync(oi => oi.Price);

            return model;
        }
        public async Task<int> CreateCourseAsync(CreateCourseViewModel model, string userId)
        {
          
            var instructor = await _context.InstructorProfiles
                                           .FirstOrDefaultAsync(i => i.UserId == userId);
            if (instructor == null) return 0;

           
            var course = new Course
            {
                Title = model.Title,
                Description = model.Description,
                Language = model.Language,
                Level = model.Level,
                ImageUrl = string.IsNullOrEmpty(model.ImageUrl) ? "default-course.jpg" : model.ImageUrl,
                IsFree = model.IsFree,
                BasePrice = model.BasePrice,
                CategoryId = model.CategoryId,
                InstructorId = instructor.Id,
                Status = "Draft", 
                NumberOfHours = 0
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync(); 

            if (model.LearningOutcomes != null && model.LearningOutcomes.Any())
            {
                foreach (var outcome in model.LearningOutcomes.Where(o => !string.IsNullOrWhiteSpace(o)))
                {
                    _context.Set<LearningOutcome>().Add(new LearningOutcome
                    {
                        CourseId = course.Id,
                        Description = outcome
                    });
                }
                await _context.SaveChangesAsync();
            }

            return course.Id; 
        }
        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _context.Category.ToListAsync();
        }
        public async Task<Course?> GetCourseForBuilderAsync(int courseId, string userId)
        {
            var instructor = await _context.Set<InstructorProfile>().FirstOrDefaultAsync(i => i.UserId == userId);
            if (instructor == null) return null;

            return await _context.Courses
                .Include(c => c.Sections)
                    .ThenInclude(s => s.Lessons)
                .FirstOrDefaultAsync(c => c.Id == courseId && c.InstructorId == instructor.Id);
        }
        public async Task<bool> PublishCourseAsync(int courseId, string userId)
        {
            var instructor = await _context.Set<InstructorProfile>().FirstOrDefaultAsync(i => i.UserId == userId);
            if (instructor == null) return false;

            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.InstructorId == instructor.Id);
            if (course == null) return false;

            course.Status = "Published";
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> AddSectionAsync(AddSectionViewModel model)
        {
            var sectionCount = await _context.Section.CountAsync(s => s.CourseId == model.CourseId);

            var section = new Section
            {
                CourseId = model.CourseId,
                Title = model.Title,
                Order = sectionCount + 1 
            };

            _context.Section.Add(section);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<bool> AddLessonAsync(AddLessonViewModel model, string videoFileName, double durationInSeconds, string? resourceFileName)
        {
            var lessonCount = await _context.Set<Lesson>().CountAsync(l => l.SectionId == model.SectionId);

            var lesson = new Lesson
            {
                SectionId = model.SectionId,
                Title = model.Title,
                Description = model.Description,
                VideoUrl = videoFileName,
                ResourceUrl = resourceFileName,
                Order = lessonCount + 1,
                IsPreview = model.IsPreview,
                DurationInSeconds = durationInSeconds 
            };

            _context.Set<Lesson>().Add(lesson);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteCourseAsync(int courseId, string userId)
        {
            
            var instructor = await _context.Set<InstructorProfile>().FirstOrDefaultAsync(i => i.UserId == userId);
            if (instructor == null) return false;

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == courseId && c.InstructorId == instructor.Id);

            if (course == null) return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<Quiz> GetOrCreateQuizAsync(int courseId, string userId)
        {
            var instructor = await _context.Set<InstructorProfile>().FirstOrDefaultAsync(i => i.UserId == userId);
            if (instructor == null) return null;

            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.InstructorId == instructor.Id);
            if (course == null) return null;

            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.CourseId == courseId);

            if (quiz == null)
            {
                quiz = new Quiz
                {
                    CourseId = courseId,
                    Title = "Final Course Quiz",
                    PassingScore = 80 
                };
                _context.Quizzes.Add(quiz);
                await _context.SaveChangesAsync();
            }

            return quiz;
        }
        public async Task<bool> AddQuestionAsync(AddQuestionViewModel model)
        {
            var question = new Question
            {
                QuizId = model.QuizId,
                QuestionText = model.QuestionText,
                OptionA = model.OptionA,
                OptionB = model.OptionB,
                OptionC = model.OptionC,
                OptionD = model.OptionD,
                CorrectAnswer = model.CorrectAnswer
            };

            _context.Set<Question>().Add(question);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}