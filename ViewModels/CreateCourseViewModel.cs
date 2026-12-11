using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduHub.ViewModels
{
    public class CreateCourseViewModel
    {
        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        public string Language { get; set; } = "English";

        [Required(ErrorMessage = "Level is required")]
        public string Level { get; set; }

        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }
        public bool IsFree { get; set; }

        public decimal? DiscountPercentage { get; set; }

        public decimal? DiscountPrice { get; set; }

        public decimal BasePrice { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        public int CategoryId { get; set; }

        public IEnumerable<SelectListItem>? Categories { get; set; }


        public List<string> LearningOutcomes { get; set; } = new List<string>();
    }
}