using GymManagementSystem.ViewModels.MembershipViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Service.Contract
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
         
        Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDownAsync(CancellationToken ct = default);

        Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDownAsync(CancellationToken ct = default);

        Task<bool> CreateMembersipAsync(CreateMembershipViewModel model, CancellationToken ct);

        Task<bool> CancelMembersShipAsync(int membershipId, CancellationToken ct);

    }
}
