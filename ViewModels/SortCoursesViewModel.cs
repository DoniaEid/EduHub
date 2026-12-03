public class SortCoursesViewModel
{
    public List<CoursesCardViewModel> DisplayedCourses { get; set; } = new();

    public string SortType { get; set; } = "all";
}