using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.AccountViewModels
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Wrong Email Format")]

        public string Email { get; set; } = default!;
    }
}
