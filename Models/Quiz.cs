namespace EduHub.Models
{
    public class Quiz
    {
        public int Id { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public string Title { get; set; } = "Final Course Quiz";


        public int PassingScore { get; set; } = 80;

        public List<Question> Questions { get; set; } = new List<Question>();

        public List<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
    }
}