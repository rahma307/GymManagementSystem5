using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? expression = default,CancellationToken ct = default);

        Task<Plan?> GetByIdAsync(int id,CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct );


    }
}
