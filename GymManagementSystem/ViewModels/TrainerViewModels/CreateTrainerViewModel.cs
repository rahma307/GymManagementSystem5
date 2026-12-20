
using System.ComponentModel.DataAnnotations;
using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.ViewModels.TrainerViewModels
{
    public class CreateTrainerViewModel
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        [Phone]
        [RegularExpression(@"^01[0125][0-9]{8}$",
            ErrorMessage = "Enter a valid Egyptian phone number.")]
        public string Phone { get; set; } = default!;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        [EnumDataType(typeof(Specialties))]
        public Specialties Specialties { get; set; }

        [Required]
        [Range(1, 9000)]
        [Display(Name = "Building number")]
        public int BuildingNumber { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$",
            ErrorMessage = "Only letters, numbers and spaces are allowed.")]
        public string Street { get; set; } = default!;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$",
            ErrorMessage = "Only letters, numbers and spaces are allowed.")]
        public string City { get; set; } = default!;
    }
}
