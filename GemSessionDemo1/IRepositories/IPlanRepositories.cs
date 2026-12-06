using GymSessionDemo1.Entities;

namespace GymSessionDemo1.IRepositories
{
    public interface IPlanRepositories
    {

          Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
          Task<Plan?> GetByIdAsync(int id, CancellationToken ct=default);

        Task<int> UpdateAsync(CancellationToken ct);
    }
}
