namespace EduHub.BusinessLogic
{
    public class QuizBL
    {
        private readonly EduHubDbContext _context;

        public QuizBL(EduHubDbContext context)
        {
            _context = context;
        }

        public async Task<Quiz?> GetQuizForStudentAsync(int courseId, ClaimsPrincipal user)
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null) return null;

            var isEnrolled = await _context.CourseEnrollments.AnyAsync(e => e.CourseId == courseId && e.StudentId == student.Id);
            if (!isEnrolled) return null;

            return await _context.Quizzes
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.CourseId == courseId);
        }

        public async Task<QuizResultViewModel?> SubmitQuizAsync(int quizId, int courseId, Dictionary<int, string> answers, ClaimsPrincipal user)
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null) return null;

            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.Id == quizId);

            if (quiz == null || !quiz.Questions.Any()) return null;

            int correctCount = 0;

            foreach (var question in quiz.Questions)
            {
                if (answers.ContainsKey(question.Id) && answers[question.Id] == question.CorrectAnswer)
                {
                    correctCount++;
                }
            }

            double percentage = ((double)correctCount / quiz.Questions.Count) * 100;
            bool isPassed = percentage >= quiz.PassingScore;

            var attempt = new QuizAttempt
            {
                QuizId = quizId,
                StudentId = student.Id,
                Score = percentage,
                IsPassed = isPassed,
                AttemptDate = DateTime.Now
            };

            _context.QuizAttempts.Add(attempt);
            await _context.SaveChangesAsync();

            return new QuizResultViewModel
            {
                QuizTitle = quiz.Title,
                TotalQuestions = quiz.Questions.Count,
                CorrectAnswers = correctCount,
                Percentage = percentage,
                PassingScore = quiz.PassingScore,
                IsPassed = isPassed,
                CourseId = courseId
            };
        }
    }
}