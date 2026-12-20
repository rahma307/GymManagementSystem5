using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Contract
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
  
        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
      
        Task<bool> HasFutureSessionsAsync(int trainerId, CancellationToken ct = default);
    }
}
