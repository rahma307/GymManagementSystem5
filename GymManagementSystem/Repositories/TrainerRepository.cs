using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories
{
    public class TrainerRepository :GenericRepository<Trainer>, ITrainerRepository
    {
 
        public TrainerRepository(GymDbContext dbContext):base(dbContext)
        {
           
        }

    
        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct);
        }

     

        public async Task<bool> HasFutureSessionsAsync(int trainerId, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AnyAsync(
                s => s.TrainerId == trainerId && s.StartDate > DateTime.Now,
                ct);
        }

        
    }
}
