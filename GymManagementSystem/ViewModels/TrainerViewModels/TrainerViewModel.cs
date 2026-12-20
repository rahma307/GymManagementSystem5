using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.ViewModels.TrainerViewModels
{
    public class TrainerViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = default!;

        public string Email { get; set; } = default!;

        public string Phone { get; set; } = default!;

        public Specialties Specialties { get; set; }

        public string Address { get; set; } = default!;
    }
}