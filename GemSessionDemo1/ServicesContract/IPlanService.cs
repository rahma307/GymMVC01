using GymSessionDemo1.ViewModels.PlanViewModels;

namespace GymSessionDemo1.ServicesContract
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModels>> GetAllPlansAsync(CancellationToken ct = default);

        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatePlan, CancellationToken ct = default);

        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
