namespace EduHub.Models
{
    public class QuizAttempt
    {
        public int Id { get; set; }

        public int QuizId { get; set; }
        public Quiz Quiz { get; set; }

        public int StudentId { get; set; }
        public StudentProfile Student { get; set; }

        public double Score { get; set; } 
        public bool IsPassed { get; set; } 
        public DateTime AttemptDate { get; set; } = DateTime.Now;
    }
}