using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.MembershipViewModels
{
    public class CreateMembershipViewModel
    {
   
        [Range(1,9000,ErrorMessage ="Must be a valid plan")]
        [Display(Name = "Plan")]

        public int PlanId { get; set; }

        [Range(1, 9000, ErrorMessage = "Must be a valid member")]
        [Display(Name="Member")]
        public int MemberId { get; set; }

        [Required(ErrorMessage ="Start date is required")]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]

        public DateTime StartDate { get; set; }

    }
}
