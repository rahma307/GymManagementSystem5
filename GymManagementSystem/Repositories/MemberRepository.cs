using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories
{
    public class MemberRepository :GenericRepository<Member>, IMemberRepository
    {
 

        public MemberRepository(GymDbContext dbContext):base(dbContext)
        {
         
        }

  

        public async Task<Member?> GetMemberByIdWithCurrentOrUpComingMemberShipAsync(int id,DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Include(m => m.MemberSubscriptions.Where(ms => ms.EndDate > now)
            .OrderBy(ms => ms.StartDate).Take(1)).ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync();
        }
    }
}
