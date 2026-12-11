
using Microsoft.AspNetCore.Authorization;


namespace EduHub.Controllers
{
    public class CourseController : Controller
    {
        private readonly CourseBL _courseBL;

        public CourseController(CourseBL courseBL)
        {
            _courseBL = courseBL;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddReview(
            int courseId,
            int rating,
            string comment)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _courseBL.AddReviewAsync(
                courseId,
                userId,
                rating,
                comment
            );

            return Json(new
            {
                success = result
            });
        }
        public async Task<IActionResult> Preview(int lessonId)
        {
            var lesson = await _courseBL.GetLessonForPreviewAsync(lessonId);

            if (lesson == null)
            {
                return NotFound("Lesson not found or not available for preview.");
            }
            return View(lesson);
        }
        public async Task<IActionResult> Details(int id)
        {
            var course = await _courseBL.GetCourseDetailsAsync(id);

            if (course == null)
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            bool isEnrolled = false;

            if (!string.IsNullOrEmpty(userId))
            {
                isEnrolled = await _courseBL.IsStudentEnrolledAsync(
                    id,
                    userId
                );
            }

            ViewBag.IsEnrolled = isEnrolled;

            return View(course);
        }

       
        [Authorize]
        public async Task<IActionResult> CoursePlayer(int id)
        {
            var course = await _courseBL.ContainCourse(id, User);

            if (course == null)
                return NotFound();

            var enrollmentId = await _courseBL.GetEnrollmentIdAsync(
                id,
                User
            );

            if (enrollmentId == 0)
                return Forbid();

            course.EnrollmentId = enrollmentId;
            course.CourseId = id;
            course.CourseTitle = course.CourseTitle;

            return View(course);
        }


        [HttpPost]
        public async Task<IActionResult> UpdateLessonProgress(
     UpdateLessonProgressViewModel model)
        {
            try
            {
                var result = await _courseBL.UpdateLessonProgressAsync(
                    model,
                    User
                );

                var courseProgress = await _courseBL.GetCourseProgressAsync(
                    model.EnrollmentId
                );

                return Json(new
                {
                    success = true,
                    lessonProgressId = result,
                    courseProgress = courseProgress
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddNote(
            int lessonId,
            string noteContent)
        {
            try
            {
                var note = await _courseBL.AddNote(
                    lessonId,
                    noteContent,
                    User
                );

                if (note == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Lesson not found."
                    });
                }

                return Json(new
                {
                    success = true,
                    noteId = note.Id,
                    noteContent = note.NoteContent,
                    createdAt = note.CreatedAt.ToString("g")
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

     
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> EditNote(
            int noteId,
            string newText)
        {
            try
            {
                var result = await _courseBL.EditNote(
                    noteId,
                    newText,
                    User
                );

                if (!result)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Note not found or you are not allowed to edit it."
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "Note updated successfully."
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteNote(int noteId)
        {
            try
            {
                var result = await _courseBL.DeleteNote(
                    noteId,
                    User
                );

                if (!result)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Note not found or you are not allowed to delete it."
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "Note deleted successfully."
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        public IActionResult GetAnnouncements(int lessonId)
        {
            if (lessonId <= 0)
                return BadRequest();

            var announcements = _courseBL.GetAnnouncements(lessonId);

            return Json(announcements);
        }



        [HttpPost]
        [Authorize]
        public async Task<IActionResult> GetCertificate(int courseId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var studentId = await _courseBL.GetStudentIdAsync(userId);

                if (studentId == 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Student profile not found."
                    });
                }

                var certificateUrl = await _courseBL.AddCertification(
                    courseId,
                    studentId
                );

                if (string.IsNullOrEmpty(certificateUrl))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Certificate could not be generated. Make sure you completed the course."
                    });
                }

                return Json(new
                {
                    success = true,
                    certificateUrl = certificateUrl
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }





    }
}
