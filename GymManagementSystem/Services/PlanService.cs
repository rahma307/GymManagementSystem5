using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Service.Contract;
using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct:ct);
            var plansViweModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                DurationDays = p.DurationDays,
                Price = p.Price,
                Description = p.Description,
                IsActive = p.IsActive

            });
            return plansViweModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdate(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);



            if (plan is null || !plan.IsActive)
                return null;


            if (await HasCurrentActiveMembershipAsync(id,ct))
                return null;

            var planToUpdate = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,

            };

            return planToUpdate;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);


            if (plan is null || !plan.IsActive)
                return false;




            if (await HasCurrentActiveMembershipAsync(id,ct) )
                return false;

            plan.Price = UpdatedPlan.Price;
            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) > 0;

            return result;
        }


        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(planId,ct);

            if (plan is null || (plan.IsActive && await HasCurrentActiveMembershipAsync(planId, ct)))
                return false;

            plan.IsActive = !plan.IsActive;

            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;

        }


        private async Task<bool> HasCurrentActiveMembershipAsync(int palnId,CancellationToken ct)
        {
            var hasActiveMembership = await _membershipRepository.AnyAsync(
            m => m.PlanId == palnId && m.EndDate > DateTime.Now,
            ct);

            return hasActiveMembership;
        }
    }
}
