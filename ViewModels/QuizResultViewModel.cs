namespace EduHub.ViewModels
{
    public class QuizResultViewModel
    {
        public string QuizTitle { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public double Percentage { get; set; }
        public int PassingScore { get; set; }
        public bool IsPassed { get; set; }
        public int CourseId { get; set; }
    }
}