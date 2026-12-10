using Microsoft.AspNetCore.Authorization;

namespace EduHub.Controllers
{
    [Authorize(Roles = "Student")]
    public class QuizController : Controller
    {
        private readonly QuizBL _quizBL;

        public QuizController(QuizBL quizBL)
        {
            _quizBL = quizBL;
        }

        public async Task<IActionResult> TakeQuiz(int courseId)
        {
            var quiz = await _quizBL.GetQuizForStudentAsync(courseId, User);

            if (quiz == null || quiz.Questions.Count == 0)
            {
                TempData["Error"] = "No quiz available or you are not enrolled.";
                return RedirectToAction("CoursePlayer", "Course", new { id = courseId });
            }

            return View(quiz);
        }

        [HttpPost]
        public async Task<IActionResult> SubmitQuiz(int quizId, int courseId, Dictionary<int, string> answers)
        {
            var resultModel = await _quizBL.SubmitQuizAsync(quizId, courseId, answers, User);

            if (resultModel == null)
            {
                return NotFound("Quiz not found or an error occurred.");
            }

            return View("Result", resultModel);
        }
    }
}