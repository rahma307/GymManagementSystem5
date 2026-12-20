using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name ="Plan")]
        public string PlanName { get; set; } = default!;

        [Required(ErrorMessage ="Description is required")]
        [StringLength(200,MinimumLength =5, ErrorMessage = "Description must be between 5 and 200")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "DurationDays is required")]
        [Range(1, 365, ErrorMessage = "Duration Days must be between 1 and 365")]
        [Display(Name = "Duriation [In Days")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.1,10000, ErrorMessage = "Price must be between 0.1 and 10000")]
        [Display(Name = "Price [EGP")]
        public decimal Price { get; set; }


    }
}
