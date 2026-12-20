using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.AccountViewModels
{
    public class ResetPasswordViewModel
    {
      
        public string Email { get; set; } = default!;

        public string Token { get; set; } = default!;

        [Required(ErrorMessage = "New Passsword is Required")]
        [DataType(DataType.Password)]
        [Display(Name ="New Password")]

        public string NewPassword { get; set; } = default!;

        [Required(ErrorMessage = "Email is Required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(NewPassword),ErrorMessage ="Password not match")]


        public string ConfirmPassword { get; set; } = default!;




    }
}
