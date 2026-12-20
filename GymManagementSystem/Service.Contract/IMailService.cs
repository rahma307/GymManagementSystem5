using GymManagementSystem.Templates;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Service.Contract
{
    public interface IMailService
    {
        Task SendEmail(Email email);

    }
}
