using GymSessionDemo1.Entities;

namespace GymSessionDemo1.IRepositories
{
    public interface IPlanRepositories
    {

          Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);

    }
}
