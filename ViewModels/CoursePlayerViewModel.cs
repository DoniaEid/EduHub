namespace EduHub.ViewModels
{
    public class CoursePlayerViewModel
    {


        public List<Section> Sections { get; set; } = new List<Section>();

        public int EnrollmentId { get; set; }

        public double PercentageCompleted { get; set; } 

        public int CourseId { get; set; }

        public string CourseTitle { get; set; }

        public bool IsQuizPassed { get; set; }


    }
}
