using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Service.Contract
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        Task<UpdatePlanViewModel?> GetPlanToUpdate(int id,CancellationToken ct = default);

        Task<bool>UpdatePlanAsync(int id, UpdatePlanViewModel UpdatePlan, CancellationToken ct = default);

        Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default);



    }
}
