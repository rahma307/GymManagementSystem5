using GymManagementSystem.ViewModels.AnalyticsViewModels;

namespace GymManagementSystem.Service.Contract
{
    public interface IAnalyticalService
    {
        Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct = default);
    }
}
