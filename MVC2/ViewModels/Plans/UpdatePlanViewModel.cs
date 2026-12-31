using System.ComponentModel.DataAnnotations;

namespace MVC2.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Name")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, MinimumLength = 2, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = default!;
        [Display(Name = "Duration (Days)")]
        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationDays { get; set; }
        [Display(Name = "Price(EGP)")]
        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be a positive value.")]
        public decimal Price { get; set; }
        public object Name { get; internal set; }
    }
}
