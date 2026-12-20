using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MembershipViewModels;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Contract
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
  
        Task<IEnumerable<Membership>> GeyAllMembershipsWithPlanAndMemberAsync(CancellationToken ct = default);

        Task<DateTime?> GetLatestMembershipEndDate(int memberId,CancellationToken ct = default);



    }
}
