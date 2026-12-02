using GymSessionDemo1.Entities;
using GymSessionDemo1.IRepositories;

namespace GymSessionDemo1.Repositories
{
    public class FakePlanRepositories : IPlanRepositories
    {
        public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            Console.WriteLine("fake plan repo");

            List<Plan> plans = new()
    {
        new Plan { Id = 1, Name = "test1" },
        new Plan { Id = 2, Name = "test2" },
        new Plan { Id = 3, Name = "test3" }
    };

            return Task.FromResult<IEnumerable<Plan>>(plans);
        }
    }
}
