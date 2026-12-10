namespace EduHub.ViewModels
{
    public class AddQuestionViewModel
    {
        public int CourseId { get; set; }
        public int QuizId { get; set; }

        [Required(ErrorMessage = "Question text is required")]
        public string QuestionText { get; set; }

        [Required(ErrorMessage = "Option A is required")]
        public string OptionA { get; set; }

        [Required(ErrorMessage = "Option B is required")]
        public string OptionB { get; set; }

        [Required(ErrorMessage = "Option C is required")]
        public string OptionC { get; set; }

        [Required(ErrorMessage = "Option D is required")]
        public string OptionD { get; set; }

        [Required(ErrorMessage = "Please select the correct answer")]
        public string CorrectAnswer { get; set; }
    }
}